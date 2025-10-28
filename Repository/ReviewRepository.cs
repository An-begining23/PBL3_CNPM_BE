using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;

using api.Helpers;
using api.Interfaces;
using api.Mappers;
using api.Models;
using Microsoft.EntityFrameworkCore;
namespace api.Repository
{
    public class ReviewRepository: IReviewRepository
    {
       private readonly ApplicationDBContext _context;
        public ReviewRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<Review> AddReviewAsync(Review review)
        {
            await _context.Reviews.AddAsync(review);
            await _context.SaveChangesAsync();
            return review;
        }

        public async Task<Review?> GetReviewByIdAsync(int id)
        {
            return await _context.Reviews.FindAsync(id);
        }
        public async Task<Review?> GetReviewByCourseIdAsync(string courseId)
        {
           return await _context.Reviews.FirstOrDefaultAsync(r => r.CourseId == courseId);
        }

        public async Task<List<Review>> GetAllReviewAsync()
        {
            return await _context.Reviews.Include(r => r.ToReviewDto()).ToListAsync();
        }
    }
}