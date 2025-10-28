using System.Collections.Generic;
using System.Threading.Tasks;
using api.Dtos.Lesson;

namespace api.Interfaces
{
    public interface ILessonRepository
    {
        Task<LessonDto?> AddLessonAsync(LessonDto lesson);
        Task<LessonDto?> UpdateLessonAsync(LessonDto lesson);
        Task<bool> RemoveLessonAsync(int id);
        Task<LessonDto?> GetLessonByIdAsync(int id);
        Task<List<LessonDto>> GetLessonsByCourseIdAsync(int courseId);
        Task<List<LessonDto>> GetAllLessonAsync();
    }
}
