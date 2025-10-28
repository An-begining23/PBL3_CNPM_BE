using api.Dtos.AnswerOfUser;
namespace api.Dtos.Answer
{
    public class AnswerResponseDto
    {
        public string AnswerId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string QuizzId { get; set; } = string.Empty;
    public string QuizzName { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public string CourseId { get; set; } = string.Empty;
    public string MarkQuizz { get; set; } = string.Empty;   
    public string TotalMark { get; set; } = string.Empty;   
    public List<AnswerOfUserResponseDto> ListAnswerOfUser { get; set; } = new List<AnswerOfUserResponseDto>();
    }
}