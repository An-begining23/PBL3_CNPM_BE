using System.ComponentModel.DataAnnotations;

namespace api.Models
{
    public class Answer
    {
        [Key]
    public string AnswerId { get; set; }= string.Empty;
    public string UserId { get; set; }= string.Empty;
    public string MarkQuizz { get; set; } = string.Empty;
    public string QuizzId { get; set; } = string.Empty;
    public List<AnswerOfUser> ListAnswerOfUser { get; set; }= new List<AnswerOfUser>();
    }
}