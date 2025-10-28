using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Student;
using api.Models;
using api.Helpers;
using api.Dtos.Course;
using api.Dtos.Lesson;
namespace api.Mappers
{
    public static class StudentMapper
    {
        public static StudentDto ToStudentDto(this Student studentModel)
        {
            return new StudentDto
            {
                UserId = studentModel.UserId,
                UserName = studentModel.UserName,
                FullName = studentModel.FullName,
                Email = studentModel.Email,
                Password = studentModel.Password,
                Token = studentModel.Token,
                Avatar = studentModel.Avatar,
                Status = studentModel.Status,
                Role = studentModel.Role,
                CreatedAt = studentModel.CreatedAt,
                lastLogin = studentModel.lastLogin,
                Lessons = studentModel.Lessons.Select(l => new LessonDto
                {
                    LessonId = l.LessonId,
                    CourseId = l.CourseId,
                    Title = l.Title,
                    Order = l.Order,
                    Description = l.Description,
                    Url = l.Url,
                    Duration = l.Duration,
                    CreatedAt = l.CreatedAt
                }).ToList()
            };
        }
        public static Student ToStudentModel(this StudentDto studentDto)
        {
            return new Student
            {
                UserId = studentDto.UserId,
                UserName = studentDto.UserName,
                FullName = studentDto.FullName,
                Email = studentDto.Email,
                Password = studentDto.Password,
                Token = studentDto.Token,
                Avatar = studentDto.Avatar,
                Status = studentDto.Status,
                Role = studentDto.Role,
                CreatedAt = studentDto.CreatedAt,
                lastLogin = studentDto.lastLogin,
                Lessons = studentDto.Lessons.Select(l => new Lesson
                {
                    LessonId = l.LessonId,
                    CourseId = l.CourseId,
                    Title = l.Title,
                    Order = l.Order,
                    Description = l.Description,
                    Url = l.Url,
                    Duration = l.Duration,
                    CreatedAt = l.CreatedAt
                }).ToList()
            };
        }
        public static List<StudentDto> ToStudentDto(this List<Student> students)
        {
            return students.Select(student => student.ToStudentDto()).ToList();
        }
        public static List<Student> ToStudentModel(this List<StudentDto> studentDtos)
        {
            return studentDtos.Select(studentDto => studentDto.ToStudentModel()).ToList();
        }
        
    }
}