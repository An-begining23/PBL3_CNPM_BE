namespace api.Dtos.AnswerOfUser
{
    public class CreateAnswerOfUserRequestDto
    {
        public string QuestionId { get; set; } = string.Empty;
    public string AnswerContent { get; set; }= string.Empty;
    }
}