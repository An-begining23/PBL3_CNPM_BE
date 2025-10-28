using System.Collections.Generic;
using System.Threading.Tasks;
using api.Models;
using api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using api.Interfaces;
namespace api.Repository
{
    public class AnswerRepository : IAnswerRepository
    {
        private readonly ApplicationDBContext _context;

        public AnswerRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public Task<Answer> CreateAnswerAsync(Answer answer)
        {
            if (answer == null)
            {
                throw new ArgumentNullException(nameof(answer), "Answer cannot be null");
            }

            // Kiểm tra xem QuizzId có tồn tại trong cơ sở dữ liệu không
            var existingQuizz = _context.Quizzes
                .FirstOrDefaultAsync(q => q.QuizzId == answer.QuizzId);

            if (existingQuizz == null)
            {
                throw new KeyNotFoundException("Quizz not found");
            }

            // Kiểm tra xem danh sách AnswerOfUser có hợp lệ không
            if (answer.ListAnswerOfUser == null || !answer.ListAnswerOfUser.Any())
            {
                throw new ArgumentException("ListAnswerOfUser cannot be null or empty");
            }

            // Thêm Answer vào DbContext
            _context.Answers.Add(answer);
            _context.SaveChanges();

            return Task.FromResult(answer);
        }

        public async Task<Answer> GetAnswerByAnswerIdAsync(string answerId)
        {
            if (string.IsNullOrEmpty(answerId))
            {
                throw new ArgumentException("AnswerId cannot be null or empty", nameof(answerId));
            }

            var answer = await _context.Answers
                .Include(a => a.ListAnswerOfUser)
                .FirstOrDefaultAsync(a => a.AnswerId == answerId);

            if (answer == null)
            {
                throw new KeyNotFoundException("Answer not found");
            }

            return answer;
        }

        public Task<List<Answer>> GetAllAnswersAsync()
        {
            var answers = _context.Answers
                .Include(a => a.ListAnswerOfUser)
                .ToListAsync();

            if (answers == null || !answers.Result.Any())
            {
                throw new KeyNotFoundException("No answers found");
            }

            return answers;
        }

        public Task<List<Answer>> GetAnswersByUserIdAsync(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                throw new ArgumentException("UserId cannot be null or empty", nameof(userId));
            }

            var answers = _context.Answers
                .Include(a => a.ListAnswerOfUser)
                .Where(a => a.UserId == userId)
                .ToListAsync();

            if (answers == null || !answers.Result.Any())
            {
                throw new KeyNotFoundException("No answers found for the specified user");
            }

            return answers;
        }
        public Task<List<Answer>> GetAnswersByQuizzIdAsync(string quizzId)
        {
            if (string.IsNullOrEmpty(quizzId))
            {
                throw new ArgumentException("QuizzId cannot be null or empty", nameof(quizzId));
            }

            var answers = _context.Answers
                .Include(a => a.ListAnswerOfUser)
                .Where(a => a.QuizzId == quizzId)
                .ToListAsync();

            if (answers == null || !answers.Result.Any())
            {
                throw new KeyNotFoundException("No answers found for the specified quiz");
            }

            return answers;
        }
        public Task<Answer> GetAnswerByAnswerId(string quizzId)
        {
            if (string.IsNullOrEmpty(quizzId))
            {
                throw new ArgumentException("QuizzId cannot be null or empty", nameof(quizzId));
            }

            var answer = _context.Answers
                .Include(a => a.ListAnswerOfUser)
                .FirstOrDefaultAsync(a => a.QuizzId == quizzId);

            if (answer == null)
            {
                throw new KeyNotFoundException("Answer not found");
            }

            return answer;
        }
    }
   
}