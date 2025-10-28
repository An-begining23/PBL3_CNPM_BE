using api.Dtos.Course;
using System;
using System.Collections.Generic;   
using System.Linq;
using System.Threading.Tasks;
using api.Models;
namespace api.Dtos.Enrollment
{
    public class CreateEnrollmentRequestDto
    {
        public string EnrollmentId { get; set; } = string.Empty;
        public string UserId { get; set; }=string.Empty;
        public string CourseId { get; set; } = string.Empty;
        public string AcceptedBy { get; set; } = string.Empty;
        public int PriceCourse { get; set; }
        public string NameUser { get; set; } = string.Empty;
        public string NameCourse { get; set; } = string.Empty;
        public string EnrolledAt { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public CourseDto? course { get; set; } = null;
    }
}