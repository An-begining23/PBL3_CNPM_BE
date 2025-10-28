using System.Collections.Generic;
using System.Threading.Tasks;
using api.Dtos.Course; // Ensure the namespace 'api.Dtos.Course' contains the 'CourseDto' class
using api.Dtos.Lesson;
using api.Dtos.User;
using api.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using api.Helpers;
using api.Dtos.Enrollment;
using api.Dtos.Review;
namespace api.Dtos.Student
{
    public class StudentDto
    {
         public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; }= string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public string Avatar { get; set; }= string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string AdminRole { get; set; } = string.Empty;
        public string CreatedAt { get; set; } = string.Empty; 
        public string lastLogin { get; set; } = string.Empty;
        public List<LessonDto> Lessons { get; set; } = new List<LessonDto>();
        public List<CourseDto> Courses { get; set; } = new List<CourseDto>();
    }
}