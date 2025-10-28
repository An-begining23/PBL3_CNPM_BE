using api.Dtos.Lesson;
namespace api.Dtos.Course
{
    public class CourseDto
    {
        public string CourseId { get; set; }= string.Empty;
        public string  Language { get; set; }= string.Empty;

        public string Title { get; set; }=string.Empty;
        public string Thumbnail { get; set; }=string.Empty;
        public string Description { get; set; }=string.Empty;
        public int Price { get; set; }
        public int TotalLessons { get; set; }
        public int Enrolled { get; set; }
        public int Duration { get; set; }
        public string CreatedAt { get; set; }=string.Empty;
        public string SkillLevel { get; set; }=string.Empty;
        public int EstimalRate { get; set; }
        public string  Status { get; set; }= string.Empty;
        public List<LessonDto> Lessons { get; set; } = new List<LessonDto>();
    }
}
