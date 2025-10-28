using System.Threading.Tasks;
using System.Collections.Generic;
using api.Models;
using api.Dtos.Course;
using api.Dtos.User;
using api.Interfaces;
using api.Data;
using Microsoft.EntityFrameworkCore;
using api.Mappers;
namespace api.Repository
{
    public class CourseRepository : ICourseRepository
    {
        private readonly ApplicationDBContext _context;
        public CourseRepository(ApplicationDBContext context)
        {
            _context = context;
        }
        public async Task<Course?> AddCourseAsync(Course course)
        {
            await _context.Courses.AddAsync(course);
            await _context.SaveChangesAsync();
            return course;
        }
        public async Task<Course?> UpdateCourseAsync(Course course)
        {
            var courseModel = await _context.Courses.FirstOrDefaultAsync(c => c.CourseId == course.CourseId);
            if (courseModel == null)
            {
                return null;
            }
            courseModel.Language = course.Language;
            courseModel.Title = course.Title;
            courseModel.Thumbnail = course.Thumbnail;
            courseModel.Description = course.Description;
            courseModel.Price = course.Price;
            courseModel.TotalLessons = course.TotalLessons;
            courseModel.Enrolled = course.Enrolled;
            courseModel.Duration = course.Duration;
            courseModel.CreatedAt = course.CreatedAt;
            courseModel.SkillLevel = course.SkillLevel;
            courseModel.EstimalRate = course.EstimalRate;
            _context.Courses.Update(courseModel);
            await _context.SaveChangesAsync();
            return courseModel;
        }
        public async Task<Course?> RemoveCourseAsync(int id)
        {
            var course = await _context.Courses.FirstOrDefaultAsync(c => c.CourseId == id.ToString());
            if (course == null)
            {
                return null;
            }
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            return course;
        }
        public async Task<Course?> GetCourseByIdAsync(int id)
        {
            var course = await _context.Courses
                .Include(c => c.User)
                .Include(c => c.Reviews)
                .Include(c => c.Lessons)
                .Include(c => c.Enrollments)
                .FirstOrDefaultAsync(c => c.CourseId == id.ToString());
            return course;
        }
        public Task<List<Course>> GetAllCoursesAsync()
        {
            return _context.Courses.Include(c => c.ToCourseDto()).ToListAsync();
        }
        public async Task<List<Course>> GetCoursesByStudentIdAsync(string userId)
        {
            var courses = await _context.Courses
                .Include(c => c.User)
                .Include(c => c.Reviews)
                .Include(c => c.Lessons)
                .Include(c => c.Enrollments)
                .Where(c => c.Enrollments.Any(e => e.UserId == userId.ToString()))
                .ToListAsync();
            var student = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId.ToString());
            if (student == null)
            {
                return null;
            }
            foreach (var course in courses)
            {
                var enrollment = await _context.Enrollments
                    .FirstOrDefaultAsync(e => e.CourseId == course.CourseId && e.UserId == student.UserId);
                if (enrollment != null)
                {
                    course.Enrollments.Add(enrollment);
                }
            }
            return courses;
        }
        public async Task<List<Course>> GetCoursesNotEnrolledByStudentIdAsync(string studentId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == studentId && u.Role == "Student");
            if (user == null)
            {
                return new List<Course>();
            }
            var nonEnrolledCourses = await _context.Courses
                .Include(c => c.User)
                .Include(c => c.Reviews)
                .Include(c => c.Lessons)
                .Include(c => c.Enrollments)
                .Where(c => !c.Enrollments.Any(e => e.UserId == studentId))
                .ToListAsync();

            return nonEnrolledCourses;
        }
        public async Task<List<Course>> GetAcceptCoursesByStudentAsync(string userId)
        {
            var student = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId && u.Role == "Student".ToLower());
            if (student == null)
            {
                return null;
            }

            var courses = await _context.Courses
                .Include(c => c.User)
                .Include(c => c.Reviews)
                .Include(c => c.Lessons)
                .Include(c => c.Enrollments)
                .Where(c => c.Enrollments.Any(e => e.UserId == userId && e.Status.ToLower() == "active" && e.IsAccepted == true))
                .ToListAsync();

            return courses;
        }
        public async Task<List<Course>> GetUnacceptCoursesByStudentAsync(string userId)
        {
            var courses = await _context.Courses
                .Include(c => c.User)
                .Include(c => c.Reviews)
                .Include(c => c.Lessons)
                .Include(c => c.Enrollments)
                .Where(c => c.Enrollments.Any(e => e.UserId == userId.ToString() && e.AcceptedBy == "Unaccepted"))
                .ToListAsync();
            return courses;
        }
    }

}