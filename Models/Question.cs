using System.Runtime.CompilerServices;
using api.Dtos.Quizz;

namespace api.Models
{
    public class Question
    {
        public string QuestionId { get; set; }=string.Empty;
        public string QuestionContent { get; set; }=string.Empty;
        public string AnswerId { get; set; }=string.Empty;
        public string OptionId { get; set; }=string.Empty;
        public string Answer { get; set; }=string.Empty;
        public string QuizzId { get; set; }=string.Empty;
        
        public List<Options> ListOptions { get; set; }= new List<Options>();
        public ICollection<Answer> Answers { get; set; }= new List<Answer>();
        public Quizz? Quizz { get; set; }
        public List<AnswerOfUser>? AnswerOfUsers { get; set; }= new List<AnswerOfUser>();
    }
}