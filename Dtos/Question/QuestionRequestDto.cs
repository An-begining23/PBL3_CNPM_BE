using System;
using api.Models;
namespace api.Dtos.Question
{
    public class QuestionRequestDto
    {
       public string QuizzId { get; set; } = string.Empty;
       public QuestionDto Question { get; set; } = new QuestionDto();
    }
}