using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using api.Data;
using api.Models;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Text;
using System.Threading.Tasks;
namespace api.Controller
{
    [ApiController]
    [Route("api/v1/overview")]
    public class OverviewController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public OverviewController(ApplicationDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetOverview()
        {
            // Tổng số khóa học
            var totalCourses = await _context.Courses.CountAsync();

            // Số lượng khóa học theo ngôn ngữ
            var englishCourses = await _context.Courses.CountAsync(c => c.Language == "English");
            var koreanCourses = await _context.Courses.CountAsync(c => c.Language == "Korean");
            var japaneseCourses = await _context.Courses.CountAsync(c => c.Language == "Japanese");
            var chineseCourses = await _context.Courses.CountAsync(c => c.Language == "Chinese");
            var totalRevenue = await _context.Enrollments
                .Where(e => e.Status == "active" && e.PriceCourse > 0) // Điều kiện: Status = "Accepted"
                .SumAsync(e => e.PriceCourse);

            // Tổng số người dùng
            var totalUsers = await _context.Users.CountAsync();

            // Tổng số enrollment
            var totalEnrollments = await _context.Enrollments.CountAsync();

            // Trả về dữ liệu
            var overview = new
            {
                TotalCourses = totalCourses,
                EnglishCourses = englishCourses,
                KoreanCourses = koreanCourses,
                JapaneseCourses = japaneseCourses,
                ChineseCourses = chineseCourses,
                TotalRevenue = totalRevenue,
                TotalUsers = totalUsers,
                TotalEnrollments = totalEnrollments,
            };

            return Ok(overview);
        }
    }
}