using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using api.Dtos.Course;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore; // Ensure this namespace contains CreateCourseRequestDto
namespace api.Mappers
{
    public static class CourseMapper
    {
      public static CourseDto ToCourseDto(this Course course)
{
    if (course == null) return null;

    return new CourseDto
    {
        CourseId = course.CourseId,
        Title = course.Title,
        Description = course.Description,
        Language = course.Language,
        Thumbnail = course.Thumbnail,
        Price = course.Price,
        TotalLessons = course.TotalLessons,
        Enrolled = course.Enrolled,
        Duration = course.Duration,
        CreatedAt = course.CreatedAt,
        SkillLevel = course.SkillLevel,
        EstimalRate = course.EstimalRate,
        Status = course.Status,
        // Thêm trường TeacherName (giáo viên) nếu có User navigation property
    };
}
        public static Course ToCourseFromCreateDto(this CreateCourseRequestDto courseDto)
        {
            return new Course
            {
                CourseId = Guid.NewGuid().ToString(),
                Title= courseDto.Title,
                Description= courseDto.Description,
                Language= courseDto.Language,
                Thumbnail= courseDto.Thumbnail,
                Price= courseDto.Price,
                TotalLessons= courseDto.TotalLessons,
                Enrolled= courseDto.Enrolled,
                Duration= courseDto.Duration,
                CreatedAt= courseDto.CreatedAt,
                SkillLevel= courseDto.SkillLevel,
                EstimalRate= courseDto.EstimalRate,
                Status= courseDto.Status
                
            };
        }
        public static List<CourseDto> ToDto(this List<Course> courses)
        {
            return courses.Select(course => course.ToCourseDto()).ToList();
        }
        public static CourseDto ToModel(this CourseDto courseModel)
        {
            return new CourseDto
            {
                CourseId= courseModel.CourseId,
                Title= courseModel.Title,
                Description= courseModel.Description,
                Language= courseModel.Language,
                Thumbnail= courseModel.Thumbnail,
                Price= courseModel.Price,
                TotalLessons= courseModel.TotalLessons,
                Enrolled= courseModel.Enrolled,
                Duration= courseModel.Duration,
                CreatedAt= courseModel.CreatedAt,
                SkillLevel= courseModel.SkillLevel,
                EstimalRate= courseModel.EstimalRate,
                Status= courseModel.Status
            };
        }
       
        
        
    }
}