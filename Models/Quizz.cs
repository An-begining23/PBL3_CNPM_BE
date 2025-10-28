using System.Runtime.CompilerServices;

namespace api.Models
{
    public class Quizz
    {
        public string QuizzId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CourseId { get; set; }= string.Empty;  // khóa ngoại
        public string TotalQuestion {get; set;}=string.Empty;
        public string CreateAt { get; set; } = string.Empty;
        public virtual Course? Course { get; set; } 
        public string QuestionId { get; set; } = string.Empty; // khóa ngoại
        public List<Question> Questions { get; set; }= new List<Question>(); 
        public List<Answer>? Answers { get; set; }
        public List<AnswerOfUser>? AnswerOfUsers { get; set; } = new List<AnswerOfUser>();
        public virtual ICollection<MarkQuizz>? MarkQuizzes { get; set; } = new List<MarkQuizz>();
    }
}