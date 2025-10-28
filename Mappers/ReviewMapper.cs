using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Review;
using api.Models;
using api.Helpers;
using api.Dtos.Course;
using api.Dtos.User;
using api.Dtos.Enrollment;
namespace api.Mappers
{
    public static class ReviewMapper
    {
        public static ReviewDto ToReviewDto(this Review reviewModel)
        {
            return new ReviewDto
            {
              
                Rating = reviewModel.Rating,
                Comment = reviewModel.Comment,
                
            };
        }
        public static Review ToReviewModel(this ReviewDto reviewDto)
        {
            return new Review
            {
               ReviewId = Guid.NewGuid().ToString(),
        CourseId = reviewDto.CourseId,
        StudentId = reviewDto.UserId,
        Comment = reviewDto.Comment,
        Rating = reviewDto.Rating,
        CreateAt = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
            };
        }
        public static List<ReviewDto> ToReviewDtoList(this List<Review> reviewModels)
        {
            return reviewModels.Select(reviewModel => new ReviewDto
            {
                
                Rating = reviewModel.Rating,
                Comment = reviewModel.Comment,
                
            }).ToList();
        }
    }
}