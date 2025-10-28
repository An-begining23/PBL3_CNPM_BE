using System.Collections.Generic;
using api.Models;
using System.ComponentModel.DataAnnotations;

namespace api.Dtos.Option
{
    public class OptionDto
    {
        public string OptionId { get; set; } = string.Empty;
            public string QuestionId { get; set; } = string.Empty;
            public string OptionText { get; set; } = string.Empty;
            public string AnswerId { get; set; } = string.Empty;
            public bool IsCorrect { get; set; } = false;
            // public List<Answer>? Answers { get; set; } = new List<Answer>();
    }
}