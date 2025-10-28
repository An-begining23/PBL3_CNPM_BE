namespace api.Models
{
    public class MarkLesson
    {
        public string MarkLessonId { get; set; }=string.Empty;
        public bool Status { get; set; }
        public string StudentId { get; set; }=string.Empty;
        public string LessonId { get; set; }=string.Empty;
        public string TotalLessons { get; set; }=string.Empty;
        public virtual Lesson? Lesson { get; set; }
        public virtual Student? Student { get; set; } 
    }
}
