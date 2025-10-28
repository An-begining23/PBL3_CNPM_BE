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
using api.Dtos.Enrollment;
namespace api.Controller
{
    [Route("/api/v1/enrollments")]
    [ApiController]
    public class EnrollmentController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly IEnrollmentRepository _enrollmentRepository;
        public EnrollmentController(ApplicationDBContext context, IEnrollmentRepository enrollmentRepository)
        {
            _context = context;
            this._enrollmentRepository = enrollmentRepository;
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [Produces("application/json")]
        [Consumes("application/json")]
        public async Task<ActionResult<List<Enrollment>>> GetAllEnrollmentsAsync()
        {
            var enrollments = await _enrollmentRepository.GetAllEnrollmentsAsync();
            return enrollments;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllEnrollment()
        {
            var enrollments = await _enrollmentRepository.GetAllEnrollmentsAsync();
            return Ok(enrollments);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDetailById([FromRoute] string id)
        {
            var enrollment = await _context.Enrollments.FirstOrDefaultAsync(c => c.EnrollmentId == id);
            if (enrollment == null)
            {
                return NotFound();
            }
            return Ok(enrollment.ToEnrollmentDto());
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEnrollment([FromRoute] string id)
        {
            var enrollment = await _enrollmentRepository.RemoveEnrollmentAsync(id);
            if (enrollment == null)
            {
                return NotFound();
            }
            return Ok(new { status = "Enrollment deleted successfully." });
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EnrollmentDto enrollmentDto)
        {
            if (enrollmentDto == null ||
                string.IsNullOrEmpty(enrollmentDto.UserId) ||
                string.IsNullOrEmpty(enrollmentDto.CourseId))
            {
                return BadRequest("UserId and CourseId are required.");
            }

            // Kiểm tra xem User và Course có tồn tại không
            var userExists = await _context.Users.AnyAsync(u => u.UserId == enrollmentDto.UserId);
            var course = await _context.Courses.FirstOrDefaultAsync(c => c.CourseId == enrollmentDto.CourseId);

            if (!userExists || course == null)
            {
                return NotFound($"User or Course does not exist. userExists: {userExists}, courseExists: {course != null}");
            }

            // Tạo đối tượng Enrollment
            var enrollmentModel = enrollmentDto.ToEnrollmentFromCreateDto();
            enrollmentModel.EnrolledAt = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
            enrollmentModel.EnrollmentId = Guid.NewGuid().ToString();

            // Lấy tên người dùng
            var nameUser = await _context.Users
                .Where(u => u.UserId == enrollmentDto.UserId)
                .Select(u => u.FullName.ToString())
                .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(nameUser))
            {
                return NotFound("User's full name could not be found.");
            }

            // Lấy tên khóa học
            var courseName = course.Title;
            if (string.IsNullOrEmpty(courseName))
            {
                return NotFound("Course name could not be found.");
            }
            TimeZoneInfo vietnamTimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
            DateTime vietnamTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, vietnamTimeZone);

            // Chuyển DateTime thành string theo định dạng mong muốn, ví dụ ISO 8601:
            string vietnamTimeString = vietnamTime.ToString("yyyy-MM-ddTHH:mm:ss");
            // Gán giá trị PriceCourse từ Price của Course
            enrollmentModel.EnrollmentId = Guid.NewGuid().ToString();
            enrollmentModel.PriceCourse = course.Price;
            enrollmentModel.NameUser = nameUser;
            enrollmentModel.NameCourse = courseName;
            enrollmentModel.TimePayment = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
            enrollmentModel.EnrolledAt = vietnamTimeString;
            enrollmentModel.Status = "false";
            enrollmentModel.AcceptedBy = "";
            enrollmentModel.Progress = "0";

            // Thêm Enrollment vào cơ sở dữ liệu
            await _context.Enrollments.AddAsync(enrollmentModel);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetDetailById), new { id = enrollmentModel.EnrollmentId }, enrollmentModel.ToEnrollmentDto());
        }
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateEnrollment(string id, [FromBody] EnrollmentDto enrollmentDto)
        {
            if (enrollmentDto == null)
                return BadRequest("Enrollment data is required.");

            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment == null)
                return NotFound("Enrollment not found.");

            bool wasStatusTrue = enrollment.Status == "active";
            bool wasIsAcceptedTrue = enrollment.IsAccepted = true;
            enrollment.IsAccepted = true;
            enrollment.Status = "active";
            // Cập nhật các trường ngoài CourseId và UserId
            if (!string.IsNullOrEmpty(enrollmentDto.Status))
                enrollment.Status = enrollmentDto.Status;

            if (!string.IsNullOrEmpty(enrollmentDto.AcceptedBy))
                enrollment.AcceptedBy = enrollmentDto.AcceptedBy;

            if (!string.IsNullOrEmpty(enrollmentDto.UserId))
            {
                var userName = await _context.Users
                    .Where(u => u.UserId == enrollmentDto.UserId)
                    .Select(u => u.FullName)
                    .FirstOrDefaultAsync();

                enrollment.UserId = enrollmentDto.UserId;
                if (userName != null)
                    enrollment.NameUser = userName;
            }

            if (string.IsNullOrEmpty(enrollment.CourseId))
                return BadRequest("Enrollment's CourseId is empty or null.");
            await _context.SaveChangesAsync();
            var courseExists = await _context.Courses.AnyAsync(c => c.CourseId == enrollment.CourseId);
            if (!courseExists)
                return BadRequest("Enrollment's CourseId does not exist.");

            if (wasIsAcceptedTrue && enrollment.Status == "active")
            {
                var lessonIds = await _context.Lesson
                    .AsNoTracking()
                    .Where(l => l.CourseId == enrollment.CourseId)
                    .Select(l => l.LessonId)
                    .ToListAsync();

                if (!lessonIds.Any())
                    return BadRequest("Không có lesson nào được tìm thấy cho Course này.");

                foreach (var lessonId in lessonIds)
                {
                    bool markExists = await _context.MarkLessons.AnyAsync(m =>
                        m.StudentId == enrollment.UserId && m.LessonId == lessonId);

                    if (!markExists)
                    {
                        var markLesson = new MarkLesson
                        {
                            MarkLessonId = Guid.NewGuid().ToString(),
                            StudentId = enrollment.UserId,
                            LessonId = lessonId,
                            Status = false,
                            Lesson = null,
                            Student = null
                        };

                        await _context.MarkLessons.AddAsync(markLesson);
                    }
                }
                await _context.SaveChangesAsync();
                var countenrolled = await _context.Enrollments.CountAsync(e => e.CourseId == enrollment.CourseId && enrollment.Status == "active");
                var existcourse = await _context.Courses.Where(c => c.CourseId == enrollment.CourseId).FirstOrDefaultAsync();
                if (existcourse != null)
                {
                    existcourse.Enrolled = countenrolled;
                }

            }
            var existcourses = await _context.Courses.Where(c => c.CourseId == enrollment.CourseId).FirstOrDefaultAsync();
            await _context.SaveChangesAsync();

            return Ok(new
            {
                status = "Enrollment updated successfully.",
                existcourses
            });
        }
        [HttpGet("user")]
public async Task<IActionResult> GetAllEnrollmentOfUser([FromQuery] string userid)
{
    if (string.IsNullOrEmpty(userid))
        return BadRequest("userid is required.");

    var enrollments = await _context.Enrollments
        .Where(e => e.UserId == userid)
        .Include(e => e.course)
        .ToListAsync();

    if (enrollments == null || enrollments.Count == 0)
        return NotFound("No enrollments found for this user.");

    var result = enrollments.Select(e => new
    {
        
        NameCourse = e.NameCourse,
        PriceCourse = e.PriceCourse,
        Status = e.Status,
        EnrolledAt = e.EnrolledAt,
    }).ToList();

    return Ok(result);
}

    }
}