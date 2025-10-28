using Microsoft.EntityFrameworkCore;
namespace api.Models
{
    public class Enrollment
    {

        public string EnrollmentId { get; set; } = string.Empty;
        public string UserId { get; set; }=string.Empty;
        public string CourseId { get; set; } = string.Empty;
        public string AcceptedBy { get; set; } = string.Empty;
        public int PriceCourse { get; set; }  
        public bool IsAccepted { get; set; }=false;
        public string TimePayment { get; set; } = string.Empty;
        public string Progress { get; set; } = "0";
        public string NameUser { get; set; } = string.Empty;
        public string NameCourse { get; set; } = string.Empty;
        public string EnrolledAt { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public Course? course { get; set; } 
        public Student? student { get; set; } 
    }
}