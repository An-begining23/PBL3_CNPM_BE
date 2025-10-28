using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
namespace api.Models
{
    public class Review
    {
        [Key]
        public string? ReviewId { get; set; }
        public string Comment { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public Student? Student { get; set; }
        public string CourseId { get; set; } = string.Empty;
        public string CreateAt { get; set; } = string.Empty;
        public Course? Course { get; set; }
    }
}