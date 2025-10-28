namespace api.Models
{
    public class MarkQuizz
    {
        public string MarkQuizzId { get; set; }=string.Empty;
        public double Score { get; set; }
        public bool Status { get; set; }
        public string TotalQuizz { get; set; }=string.Empty;
        public string StudentId { get; set; }=string.Empty;
        public string QuizzId { get; set; }=string.Empty;
        public virtual Quizz Quizz { get; set; } = new Quizz();
        public virtual Student Student { get; set; } = new Student();

    }
}