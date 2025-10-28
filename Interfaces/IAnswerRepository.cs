using System.Collections.Generic;
using System.Threading.Tasks;
using api.Models;
using api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
namespace api.Interfaces
{
    public interface IAnswerRepository
    {
        public Task<Answer> CreateAnswerAsync(Answer answer);
        public Task<Answer> GetAnswerByAnswerIdAsync(string answerId);
        public Task<Answer> GetAnswerByAnswerId(string quizzId);
        public Task<List<Answer>> GetAllAnswersAsync();
        public Task<List<Answer>> GetAnswersByUserIdAsync(string userId);
        // public Task<List<Answer>> GetAnswersByCourseIdAsync(string courseId);
        public Task<List<Answer>> GetAnswersByQuizzIdAsync(string quizzId);
        // public Task<List<Answer>> GetAnswersByCourseIdAndQuizzIdAsync(string courseId, string quizzId);
        // public Task<List<Answer>> GetAnswersByCourseIdAndUserIdAsync(string courseId, string userId);
    }
}