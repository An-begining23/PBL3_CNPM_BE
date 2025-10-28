using api.Dtos.Quizz;
using api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using api.Dtos.Question;
namespace api.Interfaces
{
    public interface IQuizzRepository
    {
        Task<Quizz?> AddQuizzAsync(Quizz Quizz);
        Task<Quizz?> UpdateQizzAsync(Quizz Quizz);
        Task<Quizz?> RemoveQuizzAsync(string QuizzId);
        Task<Quizz?> GetQuizzByIdAsync(string QuizzId);
        Task<List<Quizz>> GetQuizzByCourseIdAsync(string CourseId);
        Task<List<Quizz>> GetAllQuestionByQuizzIdAsync(string QuizzId);
        Task<List<Quizz>> AddQuestionAsync(string QuizzId, QuestionDto QuestionDto, List<Answer> Answers);

    }
}