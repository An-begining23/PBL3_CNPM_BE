using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System;
using api.Dtos.Lesson;
using api.Mappers;
using api.Interfaces;
using api.Repository;
namespace api.Controller
{
    [Route("/api/v1/lessons/")]
    [ApiController]
    public class LessonController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly ILessonRepository _lessonRepository;
        public LessonController(ApplicationDBContext context)
        {
            _context = context;
            this._lessonRepository = new LessonRepository(_context);
        }


        [HttpGet("{id}")]
        public IActionResult GetById([FromRoute] string id)
        {
            var lesson = _context.Lesson
                                 .Include(l => l.Course)  // Bao gồm thông tin Course
                                 .AsNoTracking()          // Tối ưu hiệu suất
                                 .FirstOrDefault(l => l.LessonId == id);

            if (lesson == null)
            {
                return NotFound();
            }

            return Ok(lesson.ToLessonDto());
        }

        [HttpGet("all")]
        public IActionResult GetAll()
        {
            var lessons = _context.Lesson
                                  .Include(l => l.Course)
                                  .AsNoTracking()
                                  .ToList()
                                  .Select(l => l.ToLessonDto());
            return Ok(lessons);
        }
        [HttpGet]
        public IActionResult GetByCourseId([FromQuery] string courseId)
        {
            if (string.IsNullOrEmpty(courseId))
            {
                return BadRequest("CourseID is required.");
            }
            var lessons = _context.Lesson
                            .Where(l => l.CourseId == courseId)
                            .Include(l => l.Course)
                            .AsNoTracking()
                            .Select(l => l.ToLessonDto())
                            .ToList();
            //trả về thông tin của course

            return Ok(lessons);
        }
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create([FromForm] LessonDto lessonDto, [FromForm] IFormFile Url)
        {   
            if (string.IsNullOrEmpty(lessonDto.CourseId))
            {
                return BadRequest("CourseID is required.");
            }

            // Kiểm tra CourseId hợp lệ
            var course = await _context.Courses.FindAsync(lessonDto.CourseId);
            if (course == null)
            {
                return BadRequest("Invalid CourseID.");
            }

            string savedFileName = null;

            if (Url != null && Url.Length > 0)
            {
                var validExtensions = new List<string> { ".mp4", ".mov", ".avi", ".wmv", ".mkv" };
                var ext = Path.GetExtension(Url.FileName).ToLowerInvariant();

                if (!validExtensions.Contains(ext))
                    return BadRequest("Invalid Url file extension.");

                if (Url.Length > 500 * 1024 * 1024) // giới hạn 100MB, bạn chỉnh theo nhu cầu
                    return BadRequest("File size exceeds 100 MB.");

                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", "Video");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                savedFileName = Guid.NewGuid().ToString() + ext;
                var filePath = Path.Combine(uploadsFolder, savedFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await Url.CopyToAsync(stream);
                }
            }
            else
            {
                return BadRequest("Video file is required.");
            }

            // Tạo Lesson entity
            var lesson = lessonDto.ToModel();
            lesson.LessonId = Guid.NewGuid().ToString();
            lesson.Url = savedFileName; // lưu tên file Url
            _context.Lesson.Add(lesson);
            var countTotalLesson = _context.Lesson.Count(l => l.CourseId == lessonDto.CourseId);
            course.TotalLessons = countTotalLesson + 1;
            _context.Courses.Update(course);

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = lesson.LessonId }, lesson.ToLessonDto());
        }

        [HttpPatch("{id}")][Consumes("multipart/form-data")]
        public async Task<IActionResult> Update(
            [FromRoute] string id,
            [FromForm] LessonDto lessonDto,
            [FromForm] IFormFile? video)
        {
            var lesson = await _context.Lesson.FindAsync(id);
            if (lesson == null)
                return NotFound();

            var course = await _context.Courses.FindAsync(lesson.CourseId);
            if (course == null)
                return BadRequest($"Course with ID {lessonDto.CourseId} not found.");

            if (!string.IsNullOrEmpty(lessonDto.Title))
                lesson.Title = lessonDto.Title;
            if (!string.IsNullOrEmpty(lessonDto.Title))
                lesson.Duration = lessonDto.Duration;

            if (!string.IsNullOrEmpty(lessonDto.Description))
                lesson.Description = lessonDto.Description;
            if (!string.IsNullOrEmpty(lessonDto.CourseId))
                lesson.CourseId = lessonDto.CourseId;

            lesson.CreatedAt = DateTime.Now.ToString();

            if (video != null && video.Length > 0)
            {
                var validExtensions = new List<string> { ".mp4", ".mov", ".avi", ".wmv", ".mkv" };
                var ext = Path.GetExtension(video.FileName).ToLowerInvariant();

                if (!validExtensions.Contains(ext))
                    return BadRequest("Invalid video file extension.");

                if (video.Length > 500 * 1024 * 1024)
                    return BadRequest("File size exceeds 500 MB.");

                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", "Video");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var savedFileName = Guid.NewGuid().ToString() + ext;
                var filePath = Path.Combine(uploadsFolder, savedFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await video.CopyToAsync(stream);
                }

                lesson.Url = savedFileName;
            }
            else
            {
            }

            _context.Lesson.Update(lesson);
            await _context.SaveChangesAsync();

            return Ok(new { status = "success" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] string id)
        {
            var lesson = await _context.Lesson.FindAsync(id);
            if (lesson == null)
                {
                return NotFound($"Lesson with ID {id} not found.");
                }

        try
        {
        if (!string.IsNullOrEmpty(lesson.Url))
            {
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", "Video");
            var filePath = Path.Combine(uploadsFolder, lesson.Url);
            if (System.IO.File.Exists(filePath))
            {
            System.IO.File.Delete(filePath);
            }
        }
        var course = await _context.Courses.FirstOrDefaultAsync(c => c.CourseId == lesson.CourseId);
        if (course != null && course.TotalLessons > 0)
        {
            course.TotalLessons -= 1;
            _context.Courses.Update(course);
        }
        _context.Lesson.Remove(lesson);
        await _context.SaveChangesAsync();
        return Ok(new { status = "success" });
    }
    catch (Exception ex)
    {
        return StatusCode(500, $"Error deleting lesson: {ex.Message}");
    }
}
    }
}