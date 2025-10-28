









using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Dtos.Question;
using api.Helpers;
using api.Interfaces;
using api.Mappers;
using api.Models;
using Microsoft.EntityFrameworkCore;
namespace api.Repository
{
    public class QuizzRepository : IQuizzRepository
    {
        private readonly ApplicationDBContext _context;
        public QuizzRepository(ApplicationDBContext context)
        {
            _context = context;
        }
        public async Task<Quizz?> AddQuizzAsync(Quizz quizz)
        {
            await _context.Quizzes.AddAsync(quizz);
            await _context.SaveChangesAsync();
            return quizz;
        }
        public async Task<Quizz?> UpdateQizzAsync(Quizz quizz)
        {
            var existingQuizz = await _context.Quizzes.FindAsync(quizz.QuizzId);
            if (existingQuizz != null)
            {
                existingQuizz.Title = quizz.Title;
                existingQuizz.Description = quizz.Description;
                existingQuizz.CreateAt = quizz.CreateAt;
                existingQuizz.CourseId = quizz.CourseId;
                await _context.SaveChangesAsync();
            }
            return existingQuizz;
        }
        public async Task<Quizz?> RemoveQuizzAsync(string quizzId)
        {
            var quizz = await _context.Quizzes.FindAsync(quizzId);
            if (quizz != null)
            {
                _context.Quizzes.Remove(quizz);
                await _context.SaveChangesAsync();
            }
            return quizz;
        }
        public async Task<Quizz?> GetQuizzByIdAsync(string quizzId)
        {
            return await _context.Quizzes
                .FirstOrDefaultAsync(q => q.QuizzId == quizzId);
        }
        public async Task<List<Quizz>> GetQuizzByCourseIdAsync(string courseId)
        {
            return await _context.Quizzes
                .Include(q => q.Course)
                .Where(q => q.CourseId == courseId)
                .ToListAsync();
        }
        public async Task<List<Quizz>> GetAllQuestionByQuizzIdAsync(string quizzId)
        {
            return await _context.Quizzes
                .Include(q => q.Questions)
                .ThenInclude(q => q.ListOptions)
                .Where(q => q.QuizzId == quizzId)
                .ToListAsync();
        }
        public async Task<List<Quizz>> AddQuestionAsync(string quizzId, QuestionDto questionDto, List<Answer> answers)
        {
            // Kiểm tra sự tồn tại của quiz
            var quizz = await _context.Quizzes
                .Include(q => q.Questions)
                .ThenInclude(q => q.ListOptions)
                .FirstOrDefaultAsync(q => q.QuizzId == quizzId);

            if (quizz == null)
            {
                // Nếu quiz không tồn tại, có thể ném một ngoại lệ hoặc trả về null
                throw new Exception("Quiz không tồn tại");
            }

            // Tạo câu hỏi mới từ DTO
            var question = new Question
            {
                QuestionId = Guid.NewGuid().ToString(),  // Kiểm tra ID này là hợp lệ và không bị trùng
                QuestionContent = questionDto.Content,
                QuizzId = quizzId,
                ListOptions = questionDto.ListOptions.Select(a => new Options
                {
                    OptionId = a.OptionId,
                    OptionText = a.OptionText,
                    IsCorrect = a.IsCorrect
                }).ToList(),
            };

            // Thêm câu hỏi mới vào quiz
            quizz.Questions.Add(question);

            // Lưu thay đổi vào cơ sở dữ liệu
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Xử lý ngoại lệ khi lưu dữ liệu (nếu có)
                throw new Exception("Lỗi khi lưu câu hỏi vào quiz", ex);
            }

            // Trả về quiz đã được cập nhật, chỉ lấy lại quiz với question và options
            return await _context.Quizzes
                .Include(q => q.Questions)
                .ThenInclude(q => q.ListOptions)
                .Where(q => q.QuizzId == quizzId)
                .ToListAsync();
        }

    }
}