using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using api.Dtos.User;
using api.Dtos.Course;
using api.Dtos.Lesson;
using api.Dtos.Enrollment;
using api.Dtos.Review;
using api.Helpers;
using api.Dtos.Student;
using api.Dtos.AdminUser;
namespace api.Mappers
{
    public static class UserMapper
    {
        public static UserDto ToUserDto(this User user)
        {
            return new UserDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                FullName = user.FullName,
                Email = user.Email,
                Password = user.Password,
                Token = user.Token,
                Avatar = user.Avatar,
                Status = user.Status,
                Role = user.Role,
                AdminRole = user.AdminRole,
                CreatedAt = user.CreatedAt,
                LastLogin = user.lastLogin
            };
        }
        public static StudentDto ToStudentDto(this User user)
        {
            return new StudentDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                FullName = user.FullName,
                Email = user.Email,
                Password = user.Password,
                Token = user.Token,
                Avatar = user.Avatar,
                Status = user.Status,
                Role = user.Role,
                AdminRole = user.AdminRole,
                CreatedAt = user.CreatedAt,
                lastLogin = user.lastLogin
            };
        }
        public static AdminUserDto ToAdminUserDto(this User user)
        {
            return new AdminUserDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                FullName = user.FullName,
                Email = user.Email,
                Password = user.Password,
                Token = user.Token,
                Avatar = user.Avatar,
                Status = user.Status,
                Role = user.Role,
                AdminRole = user.AdminRole,
                CreatedAt = user.CreatedAt,
                lastLogin = user.lastLogin
            };
        }
        public static List<UserDto> ToUserDtoList(this List<User> users)
        {
            return users.Select(user => user.ToUserDto()).ToList();
        }
        public static List<StudentDto> ToStudentDtoList(this List<User> users)
        {
            return users.Select(user => user.ToStudentDto()).ToList();
        }
        public static List<AdminUserDto> ToAdminUserDtoList(this List<User> users)
        {
            return users.Select(user => user.ToAdminUserDto()).ToList();
        }
        public static User ToUser(this UserDto userDto)
        {
            return new User
            {
                UserId = userDto.UserId,
                UserName = userDto.UserName,
                FullName = userDto.FullName,
                Email = userDto.Email,
                Password = userDto.Password,
                Token = userDto.Token,
                Avatar = userDto.Avatar,
                Status = userDto.Status,
                Role = userDto.Role,
                AdminRole = userDto.AdminRole,
                CreatedAt = userDto.CreatedAt,
                lastLogin = userDto.LastLogin
            };
        }
        

    }
}