using System.Collections.Generic;
using api.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Course;

using api.Helpers;
using api.Dtos.User;
namespace api.Dtos.Lesson
{
    public class LessonDto
    {
        public string LessonId { get; set; } = string.Empty;
        public string CourseId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public int Order { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public string CreatedAt { get; set; } = string.Empty;
        
    }
}