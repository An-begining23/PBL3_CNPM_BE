using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.MarkLesson;
using api.Models;
namespace api.Mappers
{
    public static class MarkLessonMapper
    {
        
        public static MarkLessonDto ToMarkLessonDto(this MarkLesson markLesson)
        {
            return new MarkLessonDto
            {
                MarkLessonId = markLesson.MarkLessonId,
                LessonId = markLesson.LessonId,
                StudentId = markLesson.StudentId,
                Status = markLesson.Status
            };
        }
    }
}