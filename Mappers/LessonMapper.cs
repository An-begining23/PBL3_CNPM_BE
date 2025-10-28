using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Lesson;
using api.Models;

namespace api.Mappers
{
    public static class LessonMapper
    {
        public static LessonDto ToLessonDto(this Lesson lesson)
        {
            return new LessonDto
            {
                LessonId=lesson.LessonId,
                CourseId = lesson.CourseId.ToString(),
                Title = lesson.Title,
                Order = lesson.Order,
                Description = lesson.Description,
                Url = lesson.Url,
                Duration = lesson.Duration,
                CreatedAt = lesson.CreatedAt
            };
        }
        // Removed duplicate ToLessonDto method to resolve the compile error.
        public static Lesson ToLessonModel(this LessonDto lessonDto)
        {
            return new Lesson
            {
                LessonId = Guid.NewGuid().ToString(),
                CourseId = lessonDto.CourseId.ToString(),
                Title = lessonDto.Title,
                Order = lessonDto.Order,
                Description = lessonDto.Description,
                Url = lessonDto.Url,
                Duration = lessonDto.Duration,
                CreatedAt = lessonDto.CreatedAt
            };
        }
        public static List<LessonDto> ToDto(this List<Lesson> lessons)
        {
            return lessons.Select(lesson => lesson.ToLessonDto()).ToList();
        }
        public static Lesson ToModel(this LessonDto lessonDto)
        {
            return new Lesson
            {
                LessonId = Guid.NewGuid().ToString(),
                CourseId = lessonDto.CourseId,
                Order = lessonDto.Order,
                Title = lessonDto.Title,
                Description = lessonDto.Description,
                Duration = lessonDto.Duration,
                Url = lessonDto.Url,
                CreatedAt = lessonDto.CreatedAt
                // Gán CourseID từ LessonDto

                // Nếu cần ánh xạ thông tin Course chi tiết, bạn có thể thêm logic để xử lý Course tại đây.
            };
        }
        public static List<LessonDto> ToLessonDto(this List<Lesson> lessons)
        {
            return lessons.Select(lesson => lesson.ToLessonDto()).ToList();
        }

    }
}