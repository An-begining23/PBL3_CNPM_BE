using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using api.Dtos.Review;
using api.Helpers;
using api.Dtos.Course;
using api.Dtos.User;
using api.Dtos.Enrollment;

namespace api.Interfaces
{
    public interface IReviewRepository
    {
        Task<Review> AddReviewAsync(Review review);
        Task<Review?> GetReviewByIdAsync(int id);
        Task<Review?> GetReviewByCourseIdAsync(string courseId);
        Task<List<Review>> GetAllReviewAsync();
       

    }
}