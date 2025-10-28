using System;
using api.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using System.Text.Json;
using System.Text;
namespace api.Dtos.Course
{
    public class UpdateCourseRequestDto
    {
        public string CourseId { get; set; }= string.Empty;
        public string  language { get; set; }= string.Empty;
        public string title { get; set; }=string.Empty;
        public string thumbnail { get; set; }=string.Empty;
        public string description { get; set; }=string.Empty;
        public int price { get; set; }
        public int totalLessons { get; set; }
        public int enrolled { get; set; }
        public int duration { get; set; }
        public string createdAt { get; set; }=string.Empty;
        public string skillLevel { get; set; }=string.Empty;
        public int EstimalRate { get; set; }
        public string  status { get; set; }= string.Empty;
        public CourseDto ToCourseFromUpdateDto()
        {
            return new CourseDto
            {
                CourseId = CourseId,
                Language = language,
                Title = title,
                Thumbnail = thumbnail,
                Description = description,
                Price = price,
                TotalLessons = totalLessons,
                Enrolled = enrolled,
                Duration = duration,
                CreatedAt = createdAt,
                SkillLevel = skillLevel,
                EstimalRate = EstimalRate,
                Status = status
            };
        }
    }
}