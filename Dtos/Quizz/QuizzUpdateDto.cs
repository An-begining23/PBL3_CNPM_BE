using Microsoft.Identity.Client;

namespace api.Dtos.Quizz
{
    public class QuizzUpdateDto
    {
        public string Title {get; set;} = string.Empty;
        public string Description {get; set;}= string.Empty;
    }
}