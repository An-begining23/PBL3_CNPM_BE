using api.Dtos.AnswerOfUser;
namespace api.Dtos.QAnswer
{
    public class CreateAnswerRequestDto
    {
    public string UserId { get; set; }= string.Empty;
    public string QuizzId { get; set; }= string.Empty;
    public List<CreateAnswerOfUserRequestDto> ListAnswerOfUser { get; set; }= new List<CreateAnswerOfUserRequestDto>();
    }
}