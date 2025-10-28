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
using api.Dtos.Review;
using api.Dtos.User;
using api.Dtos.Course;
using api.Mappers;
using api.Interfaces;
using api.Repository;
namespace api.Controller
{

    [Route("/api/v1/reviews")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly IReviewRepository _reviewRepository;

        public ReviewController(ApplicationDBContext context, IReviewRepository reviewRepository)
        {
            _context = context;
            _reviewRepository = reviewRepository;
        }

        [HttpPost]
        public async Task<IActionResult> AddReview([FromBody] ReviewDto reviewdto)
        {
            if (reviewdto == null || !ModelState.IsValid)
            {
                return BadRequest("Invalid review data. UserId and CourseId are required.");
            }
            try
            {
                var course = await _context.Courses.FindAsync(reviewdto.CourseId);
                if (course == null)
                {
                    return NotFound("Course not found.");
                }

                var user = await _context.Users.FindAsync(reviewdto.UserId);
                if (user == null)
                {
                    return NotFound("User not found.");
                }
                var reviewModel = new Review
                {
                    ReviewId = Guid.NewGuid().ToString(), 
                    CourseId = reviewdto.CourseId, 
                    StudentId = reviewdto.UserId,   
                    Comment = reviewdto.Comment, 
                    Rating = reviewdto.Rating,  
                    CreateAt = DateTime.UtcNow.AddHours(7).ToString("yyyy-MM-dd HH:mm:ss"),
                };
                int number = reviewdto.Rating;
                course.EstimalRate = ((course.EstimalRate + number + 1) / 2);
                _context.Attach(course);
                _context.Attach(user);
                await _context.Reviews.AddAsync(reviewModel);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetByCourseId), new { courseId = reviewModel.CourseId }, reviewModel);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error saving review: {ex.Message}");
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetByCourseId([FromQuery] string courseId)
        {
            if (string.IsNullOrEmpty(courseId))
            {
                return BadRequest("courseId parameter is required");
            }
            var reviews = await _context.Reviews
                .Where(r => r.CourseId == courseId)
                .Select(r => new
                {
                    r.ReviewId,
                    r.Comment,
                    r.Rating,
                    r.StudentId,
                    UserName = _context.Users
                        .Where(u => u.UserId == r.StudentId)
                        .Select(u => u.FullName)
                        .FirstOrDefault(),
                    r.CourseId,
                    r.CreateAt,

                })
                .ToListAsync();

            return Ok(reviews);
        }
    }
}