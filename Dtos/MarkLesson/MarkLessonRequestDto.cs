namespace api.Dtos.MarkLesson
{
    public class MarkLessonRequestDto
    {
         public string MarkLessonId { get; set; }=string.Empty;
        public bool Status { get; set; }
        public string StudentId { get; set; }=string.Empty;
        public string LessonId { get; set; }=string.Empty;
        public string TotalLessons { get; set; }=string.Empty;
    }
}