using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using api.Data;
using api.Mappers;
using api.Dtos.Course;
using Microsoft.AspNetCore.Http;
using System;
using api.Interfaces;
using api.Repository;
using api.Dtos.Lesson;
using Microsoft.VisualBasic;
namespace api.Controller
{
    [Route("/api/v1/courses/")]
    [ApiController]
    [Produces("application/json")]
    [Consumes("application/json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public class CourseController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly ICourseRepository _courseRepository;
        private readonly IEnrollmentRepository _enrollmentRepository;

        public CourseController(ApplicationDBContext context, ICourseRepository courseRepository, IEnrollmentRepository enrollmentRepository)
        {
            _context = context;
            this._courseRepository = courseRepository;
            this._enrollmentRepository = enrollmentRepository;
        }
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create([FromForm] CreateCourseRequestDto courseDto, [FromForm] IFormFile thumbnail)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            string savedFileName = null;

            if (thumbnail != null && thumbnail.Length > 0)
            {
                var validExtensions = new List<string> { ".jpg", ".jpeg", ".png", ".gif" };
                var ext = Path.GetExtension(thumbnail.FileName).ToLowerInvariant();

                if (!validExtensions.Contains(ext))
                    return BadRequest("Invalid file extension.");

                if (thumbnail.Length > 500 * 1024 * 1024)
                    return BadRequest("File size exceeds 5 MB.");

                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", "Image");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                savedFileName = Guid.NewGuid().ToString() + ext;
                var filePath = Path.Combine(uploadsFolder, savedFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await thumbnail.CopyToAsync(stream);
                }
            }
            TimeZoneInfo vietnamTimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
            DateTime vietnamTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, vietnamTimeZone);

            // Chuyển DateTime thành string theo định dạng mong muốn, ví dụ ISO 8601:
            string vietnamTimeString = vietnamTime.ToString("yyyy-MM-ddTHH:mm:ss");
            var course = new Course
            {
                CourseId = Guid.NewGuid().ToString(),
                Title = courseDto.Title,
                Description = courseDto.Description,
                Language = courseDto.Language,
                Thumbnail = savedFileName,  // Lưu tên file ảnh
                Price = courseDto.Price,
                TotalLessons = courseDto.TotalLessons,
                Enrolled = 0,
                Duration = courseDto.Duration,
                CreatedAt = vietnamTimeString,
                SkillLevel = courseDto.SkillLevel,
                EstimalRate = courseDto.EstimalRate,
                Status = courseDto.Status
            };

            await _courseRepository.AddCourseAsync(course);

            // Tạo URL ảnh thumbnail trả về (giả sử bạn cho truy cập thư mục Uploads qua /uploads)
            string baseUrl = $"{Request.Scheme}://{Request.Host}";
            string thumbnailUrl = savedFileName != null ? $"{baseUrl}/uploads/{savedFileName}" : null;

            return Ok(new
            {
                course.CourseId,
                course.Title,
                course.Description,
                course.Language,
                ThumbnailUrl = thumbnailUrl,
                course.Price,
                course.TotalLessons,
                course.Enrolled,
                course.Duration,
                course.CreatedAt,
                course.SkillLevel,
                course.EstimalRate,
                course.Status
            });
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Produces("application/json")]
        [Consumes("application/json")]
        public async Task<ActionResult<List<CourseDto>>> GetAllCoursesAsync()
        {
            var courses = await _context.Courses
                .Include(c => c.User)
                .Include(c => c.Lessons)
                .Include(c => c.Reviews)
                .ToListAsync();

            var courseDtos = courses.Select(c => c.ToCourseDto()).ToList();

            return Ok(courseDtos);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDetailById([FromRoute] string id)
        {
            var course = await _context.Courses.FirstOrDefaultAsync(c => c.CourseId == id);
            if (course == null)
            {
                return NotFound();
            }
            return Ok(course.ToCourseDto());
        }

        [HttpPatch("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Update(
            [FromRoute] string id,
            [FromForm] UpdateCourseRequestDto courseDto,
            [FromForm] IFormFile? thumbnail)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
                return NotFound();

            if (!string.IsNullOrEmpty(courseDto.title))
                course.Title = courseDto.title;

            if (!string.IsNullOrEmpty(courseDto.description))
                course.Description = courseDto.description;

            if (!string.IsNullOrEmpty(courseDto.language))
                course.Language = courseDto.language;

            if (courseDto.price > 0)
                course.Price = courseDto.price;

            if (courseDto.totalLessons > 0)
                course.TotalLessons = courseDto.totalLessons;

            if (courseDto.enrolled >= 0) // Enrolled có thể = 0
                course.Enrolled = courseDto.enrolled;

            if (courseDto.duration > 0)
                course.Duration = courseDto.duration;

            if (!string.IsNullOrEmpty(courseDto.skillLevel))
                course.SkillLevel = courseDto.skillLevel;

            if (courseDto.EstimalRate > 0)
                course.EstimalRate = courseDto.EstimalRate;

            if (!string.IsNullOrEmpty(courseDto.status))
                course.Status = courseDto.status;

            course.CreatedAt = DateTime.UtcNow.ToString();

            if (thumbnail != null && thumbnail.Length > 0)
            {
                var validExtensions = new List<string> { ".jpg", ".jpeg", ".png", ".gif" };
                var ext = Path.GetExtension(thumbnail.FileName).ToLowerInvariant();

                if (!validExtensions.Contains(ext))
                    return BadRequest("Invalid file extension.");

                if (thumbnail.Length > 5 * 1024 * 1024)
                    return BadRequest("File size exceeds 5 MB.");

                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", "Image");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var savedFileName = Guid.NewGuid().ToString() + ext;
                var filePath = Path.Combine(uploadsFolder, savedFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await thumbnail.CopyToAsync(stream);
                }

                course.Thumbnail = savedFileName;
            }

            _context.Courses.Update(course);
            await _context.SaveChangesAsync();

            return Ok(new { status = "success" });
        }



        [HttpDelete("{courseid}")]
        public async Task<IActionResult> DeleteCourse([FromRoute] string courseid)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existcourse = await _context.Courses.FirstOrDefaultAsync(c => c.CourseId == courseid);
                if (existcourse == null)
                    return NotFound($"Không tìm thấy khóa học với ID '{courseid}'.");

                var listenrollments = await _context.Enrollments.Where(c => c.CourseId == courseid).ToListAsync();
                var listreviews = await _context.Reviews.Where(r => r.CourseId == courseid).ToListAsync();
                var listlessons = await _context.Lessons.Where(l => l.CourseId == courseid).ToListAsync();
                var existquizz = await _context.Quizzes.FirstOrDefaultAsync(q => q.CourseId == courseid);

                _context.Reviews.RemoveRange(listreviews);
                _context.Enrollments.RemoveRange(listenrollments);

                var lessonIds = listlessons.Select(l => l.LessonId).ToList();
                var markLessons = await _context.MarkLessons.Where(m => lessonIds.Contains(m.LessonId)).ToListAsync();
                _context.MarkLessons.RemoveRange(markLessons);
                _context.Lessons.RemoveRange(listlessons);

                if (existquizz != null)
                {
                    var listanswer = await _context.Answers.Where(a => a.QuizzId == existquizz.QuizzId).ToListAsync();
                    var answerIds = listanswer.Select(a => a.AnswerId).ToList();
                    var answerOfUsers = await _context.AnswerOfUsers.Where(au => answerIds.Contains(au.AnswerId)).ToListAsync();
                    _context.AnswerOfUsers.RemoveRange(answerOfUsers);
                    _context.Answers.RemoveRange(listanswer);

                    var listquestion = await _context.Questions.Where(q => q.QuizzId == existquizz.QuizzId).ToListAsync();
                    var questionIds = listquestion.Select(q => q.QuestionId).ToList();
                    var listoption = await _context.Options.Where(o => questionIds.Contains(o.QuestionId)).ToListAsync();
                    _context.Options.RemoveRange(listoption);
                    _context.Questions.RemoveRange(listquestion);

                    _context.Quizzes.Remove(existquizz);
                }

                if (!string.IsNullOrEmpty(existcourse.Thumbnail))
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", "Image");
                    var filePath = Path.Combine(uploadsFolder, existcourse.Thumbnail);
                    try
                    {
                        if (System.IO.File.Exists(filePath))
                        {
                            System.IO.File.Delete(filePath);
                        }
                    }
                    catch
                    {
                    }
                }

                _context.Courses.Remove(existcourse);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { status = "success" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, "Xảy ra lỗi khi xóa khóa học");
            }
        }
        //
        [HttpGet("none-enrolled/{studentId}")]
        public async Task<IActionResult> GetRecommendedCourses([FromRoute] string studentId)
        {


            var recommendedCourses = await _courseRepository.GetCoursesNotEnrolledByStudentIdAsync(studentId);



            return Ok(recommendedCourses);
        }
        [HttpGet("none-accepted/{userId}")]
        public async Task<IActionResult> GetNonAcceptedCourses([FromRoute] string userId)
        {
            var userExists = await _context.Users.AnyAsync(u => u.UserId == userId);
            if (!userExists)
            {
                return NotFound(new { status = "fail", message = "User not found." });
            }
            var courses = await _courseRepository.GetUnacceptCoursesByStudentAsync(userId);
            if (courses == null || !courses.Any())
            {
                return NotFound(new { status = "fail", message = "Không có khóa học chưa được duyệt." });
            }
            return Ok(courses);
        }
        [HttpGet("accepted")]
        public async Task<IActionResult> GetAcceptedCourses([FromQuery] string userId)
        {
            var student = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId && u.Role == "Student");
            if (student == null)
            {
                return NotFound(new { status = "fail", message = "Student not found." });
            }
            var acceptedEnrollments = await _context.Enrollments
                .Where(e => e.UserId == userId && e.IsAccepted == true)
                .ToListAsync();

            if (acceptedEnrollments == null || !acceptedEnrollments.Any())
            {
                return Ok(new { status = "fail", message = "No accepted courses found for this student." });
            }

            var acceptedCourseIds = acceptedEnrollments.Select(e => e.CourseId).Distinct().ToList();
            var acceptedCourses = await _context.Courses
                .Include(c => c.User)
                .Include(c => c.Lessons)
                .Include(c => c.Enrollments)
                .Where(c => acceptedCourseIds.Contains(c.CourseId))
                .ToListAsync();

            var allLessons = await _context.Lessons
                .Where(l => acceptedCourseIds.Contains(l.CourseId))
                .ToListAsync();

            var lessonIds = allLessons.Select(l => l.LessonId).ToList();

            var markLessons = await _context.MarkLessons
                .Where(m => lessonIds.Contains(m.LessonId) && m.StudentId == userId)
                .ToListAsync();

            var result = acceptedCourses.Select(course => new
            {
                CourseId = course.CourseId,
                Title = course.Title,
                Description = course.Description,
                Language = course.Language,
                Price = course.Price,
                SkillLevel = course.SkillLevel,
                Duration = course.Duration,
                Thumbnail = course.Thumbnail,
                CreatedAt = course.CreatedAt,
                EstimalRate = course.EstimalRate,
                Teacher = course.User?.FullName ?? "Unknown",
                LessonsCount = course.Lessons?.Count ?? 0,
                EnrolledCount = course.Enrollments?.Count ?? 0,
                Status = course.Status,
                Lessons = allLessons
                    .Where(l => l.CourseId == course.CourseId)
                    .Select(l =>
                    {
                        var mark = markLessons.FirstOrDefault(m => m.LessonId == l.LessonId);
                        return new
                        {
                            LessonId = l.LessonId,
                            LessonTitle = l.Title,
                            l.Description,
                            l.Url,
                            l.Order,
                            l.CreatedAt,
                            IsFinished = mark != null ? mark.Status : false
                        };
                    }).ToList(),
                Progress = allLessons
                    .Where(l => l.CourseId == course.CourseId)
                    .Count(l => markLessons.Any(m => m.LessonId == l.LessonId && m.Status))
            });

            return Ok(result);
        }
        [HttpGet("detailAccepted")]
        public async Task<IActionResult> GetDetailCourseById([FromQuery] string courseid, string userid)
        {
            var student = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userid && u.Role == "Student");
            if (student == null)
            {
                return NotFound(new { status = "fail", message = "Student not found." });
            }
            var course = await _context.Courses
                .Include(c => c.User)
                .Include(c => c.Lessons)
                .Include(c => c.Enrollments)
                .FirstOrDefaultAsync(c => c.CourseId == courseid);

            if (course == null)
            {
                return Ok(new { status = "fail", message = "No accepted course found for this student." });
            }
            var lessonIds = course.Lessons.Select(l => l.LessonId).ToList();

            var markLessons = await _context.MarkLessons
                .Where(m => lessonIds.Contains(m.LessonId) && m.StudentId == userid)
                .ToListAsync();

            var result = new
            {
                CourseId = course.CourseId,
                Title = course.Title,
                Description = course.Description,
                Language = course.Language,
                Price = course.Price,
                SkillLevel = course.SkillLevel,
                Duration = course.Duration,
                Thumbnail = course.Thumbnail,
                CreatedAt = course.CreatedAt,
                EstimalRate = course.EstimalRate,
                Teacher = course.User?.FullName ?? "Unknown",
                LessonsCount = course.Lessons?.Count ?? 0,
                EnrolledCount = course.Enrollments?.Count ?? 0,
                Status = course.Status,
                Lessons = course.Lessons.Select(l =>
                {
                    var mark = markLessons.FirstOrDefault(m => m.LessonId == l.LessonId);
                    return new
                    {
                        LessonId = l.LessonId,
                        LessonTitle = l.Title,
                        l.Description,
                        l.Url,
                        l.Order,
                        l.CreatedAt,
                        IsFinished = mark != null ? mark.Status : false
                    };
                }).ToList()
            };

            return Ok(result);
        }
    }
}
