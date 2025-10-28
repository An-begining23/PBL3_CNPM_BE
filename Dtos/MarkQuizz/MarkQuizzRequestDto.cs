namespace api.Dtos.MarkQuizz
{
    public class MarkQuizzRequestDto
    {
          public string MarkQuizzId { get; set; }=string.Empty;
        public double Score { get; set; }
        public bool Status { get; set; }
        public string TotalQuizz { get; set; }=string.Empty;
        public string StudentId { get; set; }=string.Empty;
        public string QuizzId { get; set; }=string.Empty;

    }
}