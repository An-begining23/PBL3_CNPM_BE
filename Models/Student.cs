using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using api.Dtos.Enrollment;
using api.Dtos.User;
using api.Dtos.Course;

namespace api.Models
{
    public class Student : User
    {
        public string StudentId { get; set; }=null!;
        public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
        public virtual ICollection<Bill> Bills { get; set; } = new List<Bill>();
        public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
        public virtual ICollection<MarkLesson> MarkLessons { get; set; } = new List<MarkLesson>();
        public virtual ICollection<MarkQuizz> MarkQuizzes { get; set; } = new List<MarkQuizz>();
    }
}