using System.Threading.Tasks;
using System.Collections.Generic;
using api.Models;
using api.Dtos.Course;
using api.Dtos.User;
namespace api.Interfaces
{
    public interface ICourseRepository
    {
        Task<Course?> AddCourseAsync(Course course);
        Task<Course?> UpdateCourseAsync(Course course);
        Task<Course?> RemoveCourseAsync(int id);
        Task<Course?> GetCourseByIdAsync(int id);
        Task<List<Course>> GetAllCoursesAsync();
        Task<List<Course>> GetCoursesByStudentIdAsync(string userId);
        Task<List<Course>> GetAcceptCoursesByStudentAsync(string userId);
        Task<List<Course>> GetUnacceptCoursesByStudentAsync(string userId);
        Task<List<Course>> GetCoursesNotEnrolledByStudentIdAsync(string userId);

    }
}