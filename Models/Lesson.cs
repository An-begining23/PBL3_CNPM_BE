namespace api.Models
{
    public class Lesson
    {
        public string LessonId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public string CourseId { get; set; } = string.Empty;
        public string CreatedAt { get; set; } = string.Empty;
        public int Order { get; set; }
        public Course Course { get; set; } = null!;
        public virtual ICollection<MarkLesson> MarkLessons { get; set; } = new List<MarkLesson>();
    }
}