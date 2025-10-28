using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System;
using api.Mappers;
using api.Dtos;

using Microsoft.EntityFrameworkCore.Update.Internal;
namespace api.Controllers
{
    [ApiController]
    [Route("api/v1/admin")]
    [Produces("application/json")]
    public class AdminContentController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        public AdminContentController(ApplicationDBContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllCoursesAsync()
        {
            var courses = await _context.Courses.ToListAsync();
            return Ok(courses);
        }
        [HttpPost("content/add")]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> AddCourseAsync([FromBody] Course course)
        {
            var currentCourse = await _context.Courses.FirstOrDefaultAsync(c => c.CourseId == course.CourseId);
            if (currentCourse != null)
            {
                return Conflict($"Course with ID {course.CourseId} already exists.");
            }
            await _context.Courses.AddAsync(course);
            await _context.SaveChangesAsync();
            return Ok(course);
        }
[HttpPut("/course/{courseId}")]
 [Consumes("application/json")]
 [ProducesResponseType(StatusCodes.Status200OK)]
 [ProducesResponseType(StatusCodes.Status400BadRequest)]
 [ProducesResponseType(StatusCodes.Status404NotFound)]
 public async Task<IActionResult> UpdateCourseAsync([FromBody] Course course)
 {
     var currnentCourse = await _context.Courses.FirstOrDefaultAsync(c => c.CourseId == course.CourseId);
     if (currnentCourse == null)
     {
         return NotFound($"Course with ID {course.CourseId} not found.");
     }
     
     _context.Courses.Update(course);
     var enrollment = await _context.Enrollments.FirstOrDefaultAsync(e => e.CourseId == course.CourseId);
     await _context.SaveChangesAsync();
     return Ok(course);
 }
        [HttpDelete("content/delete/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCourseAsync([FromRoute] Guid id)
        {
            var currentCourse = await _context.Courses.FirstOrDefaultAsync(c => c.CourseId == id.ToString());
            if (currentCourse == null)
            {
                return NotFound($"Course with ID {id} not found.");
            }
            _context.Courses.Remove(currentCourse);
            await _context.SaveChangesAsync();
            return Ok(currentCourse);
        }
        [HttpPost("content/add/lesson")]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> AddlessonAsync([FromBody] Lesson lesson)
        {
            var currentLesson = await _context.Lessons.FirstOrDefaultAsync(l => l.LessonId == lesson.LessonId);
            if (currentLesson != null)
            {
                return Conflict($"Lesson with ID {lesson.LessonId} already exists.");
            }
            await _context.Lessons.AddAsync(lesson);
            await _context.SaveChangesAsync();
            return Ok(lesson);
        }


    }
}
