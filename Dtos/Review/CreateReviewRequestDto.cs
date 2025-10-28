namespace api.Dtos.Review
{
    public class CreateReviewRequestDto
    {
         public int ReviewId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string NameUser { get; set; } = string.Empty;
        public string CourseId { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public string CreateAt { get; set; } = string.Empty;
    }
}