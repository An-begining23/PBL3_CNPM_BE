using System.ComponentModel.DataAnnotations;

namespace api.Models
{
    public class Course
    {
        [Key]
        public string CourseId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Price { get; set; }=0;
        public string SkillLevel { get; set; } = string.Empty;
        public int Duration { get; set; }=0;
        public string Thumbnail { get; set; } = string.Empty;
        public int Enrolled { get; set; }=0;
        public string CreatedAt { get; set; } = string.Empty;
        public int EstimalRate { get; set; }=0;
        public int TotalLessons { get; set; }=0;
        public string Status { get; set; } = string.Empty;
        public User? User { get; set; }
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Bill> Bills { get; set; } = new List<Bill>();
        public ICollection<Quizz> Quizzes { get; set; } = new List<Quizz>();
        public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
