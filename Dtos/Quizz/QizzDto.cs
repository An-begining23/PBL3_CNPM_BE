using api.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using System.Collections.Generic;
namespace api.Dtos.Quizz
{
    public class QuizzDto
    {
        public string QuizzId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string CreateAt { get; set; } = string.Empty; 
        public string CourseId { get; set; }= string.Empty;  // khóa ngoại
        public string Description { get; set; } = string.Empty;
        
    }
}