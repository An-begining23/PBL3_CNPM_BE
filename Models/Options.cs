namespace api.Models
{
    public class Options
    {
            public string OptionId { get; set; } = string.Empty;
            public string QuestionId { get; set; } = string.Empty;
            public string OptionText { get; set; } = string.Empty;
            public string AnswerId { get; set; } = string.Empty;
            public bool IsCorrect { get; set; } = false;
            public Question? Question { get; set; } 
            public List<Answer>? Answers { get; set; } = new List<Answer>();
    }
}