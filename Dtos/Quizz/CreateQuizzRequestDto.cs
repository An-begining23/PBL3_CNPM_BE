namespace api.Dtos.Quizz
{
    public class CreateQuizzRequestDto
    {
        public string QuizzId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string CreateAt { get; set; } = string.Empty;
        public string CourseId { get; set; } = string.Empty;  // khóa ngoại
        public string Description { get; set; } = string.Empty;

    }
}