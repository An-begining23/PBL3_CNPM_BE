using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using api.Data;
using api.Models;
using api.Mappers;
using api.Dtos.MarkLesson;
using Microsoft.VisualBasic;

namespace api.Controller
{

    [ApiController]
    [Route("api/v1/marklesson")]
    public class MarkLessonController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public MarkLessonController(ApplicationDBContext context)
        {
            _context = context;
        }
        [HttpPatch("{lessonid}")]
        public async Task<IActionResult> IsFinishLesson([FromRoute] string lessonid, [FromBody] MarkLessonUpdateDto dto)
        {
            var existlesson = await _context.Lesson.FirstOrDefaultAsync(l => l.LessonId == lessonid);
            if (existlesson == null)
                return BadRequest("Lesson Not Found");

            var existstudent = await _context.Users.FirstOrDefaultAsync(u => u.UserId == dto.StudentId);
            if (existstudent == null)
                return BadRequest(new{lessonid = lessonid, userid = dto.StudentId});

            var markLesson = await _context.MarkLessons
                .FirstOrDefaultAsync(m => m.LessonId == lessonid && m.StudentId == dto.StudentId);

            if (markLesson == null)
            {
                return BadRequest("No Lesson ");
            }
            else
            {
                markLesson.Status = true;
                _context.MarkLessons.Update(markLesson);
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = "Lesson status updated successfully." });
        }

    }


}

