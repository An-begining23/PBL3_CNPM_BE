namespace api.Dtos.Question
{
    public class QuestionUpdateDto
    {
         public string Content { get; set; }
    public List<OptionUpdateDto.OptionUpdateDto> ListOptions { get; set; } = new List<OptionUpdateDto.OptionUpdateDto>();
    }
}