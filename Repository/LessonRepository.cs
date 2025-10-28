using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using api.Dtos.Lesson;
using api.Interfaces;
using api.Data;
using Microsoft.EntityFrameworkCore;
using api.Mappers;

namespace api.Repository
{
    public class LessonRepository : ILessonRepository
    {
        private readonly ApplicationDBContext _context;

        public LessonRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<LessonDto?> AddLessonAsync(LessonDto lessonDto)
        {
            var course = await _context.Courses.FindAsync(lessonDto.CourseId);
            if (course == null) return null;

            var lesson = lessonDto.ToModel();
            _context.Lesson.Add(lesson);
            await _context.SaveChangesAsync();
            return lesson.ToLessonDto();
        }

        public async Task<LessonDto?> UpdateLessonAsync(LessonDto lessonDto)
        {
            var lesson = await _context.Lesson.FindAsync(lessonDto.LessonId);
            if (lesson == null) return null;

            lesson.Title = lessonDto.Title;
            lesson.Description = lessonDto.Description;
            lesson.Url = lessonDto.Url;
            lesson.Duration = lessonDto.Duration;
            lesson.CreatedAt = lessonDto.CreatedAt;
            lesson.CourseId = lessonDto.CourseId;

            _context.Lesson.Update(lesson);
            await _context.SaveChangesAsync();
            return lesson.ToLessonDto();
        }

        public async Task<bool> RemoveLessonAsync(int id)
        {
            var lesson = await _context.Lesson.FindAsync(id);
            if (lesson == null) return false;

            _context.Lesson.Remove(lesson);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<LessonDto?> GetLessonByIdAsync(int id)
        {
            var lesson = await _context.Lesson
                .Include(l => l.Course)
                .FirstOrDefaultAsync(l => l.LessonId == id.ToString());

            return lesson == null ? null : lesson.ToLessonDto();
        }

        public async Task<List<LessonDto>> GetLessonsByCourseIdAsync(int courseId)
        {
            var lessons = await _context.Lesson
                .Where(l => l.CourseId == courseId.ToString())
                .Include(l => l.Course)
                .ToListAsync();

            return lessons.ToLessonDto();
        }

        public async Task<List<LessonDto>> GetAllLessonAsync()
        {
            var lessons = await _context.Lesson
                .Include(l => l.Course)
                .ToListAsync();

            return lessons.ToLessonDto();
        }
    }
}
