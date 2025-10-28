using System.ComponentModel.DataAnnotations;

namespace api.Models
{
    public class AnswerOfUser
    {
        [Key]
        public string AnswerOfUserId { get; set; } = string.Empty;
        public string AnswerContent { get; set; } = string.Empty;// truyền vào optionid
        public string AnswerId { get; set; } = string.Empty;
        public string QuestionId { get; set; } = string.Empty;
        public Question? Question { get; set; } = null!;
        public Answer Answer { get; set; } = null!;
        public User User { get; set; } = null!;
    }
}
