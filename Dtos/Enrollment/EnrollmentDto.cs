using api.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Course;

namespace api.Dtos.Enrollment
{
    public class EnrollmentDto
    {
       public string EnrollmentId { get; set; } = string.Empty;
        public string UserId { get; set; }=string.Empty;
        public string CourseId { get; set; } = string.Empty;
        public string AcceptedBy { get; set; } = string.Empty;
        public int PriceCourse { get; set; }  
        public string StatusPayment { get; set; } = string.Empty;
        public string TimePayment { get; set; } = string.Empty;
        public string Progress { get; set; } = "0";
        public string NameUser { get; set; } = string.Empty;
        public string NameCourse { get; set; } = string.Empty;
        public string EnrolledAt { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public CourseDto? course { get; set; } 
       
        
    }
}