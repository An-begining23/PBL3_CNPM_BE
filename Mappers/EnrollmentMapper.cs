using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Enrollment;
using api.Models;
using api.Dtos.User;
using api.Dtos.Course;
using api.Dtos.Review;
using api.Helpers;
using api.Dtos;
namespace api.Mappers
{
    public static class EnrollmentMapper
    {
        public static EnrollmentDto ToEnrollmentDto(this Enrollment enrollmentModel)
        {
            return new EnrollmentDto
            {
                EnrollmentId = enrollmentModel.EnrollmentId,
                UserId = enrollmentModel.UserId,
                CourseId = enrollmentModel.CourseId,
                AcceptedBy = enrollmentModel.AcceptedBy,
                PriceCourse = enrollmentModel.PriceCourse,
                NameUser = enrollmentModel.NameUser,
                NameCourse = enrollmentModel.NameCourse,
                EnrolledAt = enrollmentModel.EnrolledAt,
                Status = enrollmentModel.Status
            };
        }
        public static Enrollment ToEnrollmentModel(this EnrollmentDto enrollmentDto)
        {
            return new Enrollment
            {
                EnrollmentId = string.IsNullOrEmpty(enrollmentDto.EnrollmentId)
            ? Guid.NewGuid().ToString()
            : enrollmentDto.EnrollmentId,
                UserId = enrollmentDto.UserId,
                CourseId = enrollmentDto.CourseId,
                AcceptedBy = enrollmentDto.AcceptedBy,
                PriceCourse = enrollmentDto.PriceCourse,
                NameUser = enrollmentDto.NameUser,
                NameCourse = enrollmentDto.NameCourse,
                EnrolledAt = enrollmentDto.EnrolledAt,
                Status = enrollmentDto.Status
            };
        }
        public static List<EnrollmentDto> ToEnrollmentDtoList(this List<Enrollment> enrollmentModels)
        {
            return enrollmentModels.Select(enrollmentModel => new EnrollmentDto
            {
                EnrollmentId = Guid.NewGuid().ToString(),
                UserId = enrollmentModel.UserId,
                CourseId = enrollmentModel.CourseId,
                AcceptedBy = enrollmentModel.AcceptedBy,
                PriceCourse = enrollmentModel.PriceCourse,
                NameUser = enrollmentModel.NameUser,
                NameCourse = enrollmentModel.NameCourse,
                EnrolledAt = enrollmentModel.EnrolledAt,
                Status = enrollmentModel.Status
            }).ToList();
        }
        public static List<Enrollment> ToEnrollmentModelList(this List<EnrollmentDto> enrollmentDtos)
        {
            return enrollmentDtos.Select(enrollmentDto => new Enrollment
            {
                EnrollmentId = Guid.NewGuid().ToString(),
                UserId = enrollmentDto.UserId,
                CourseId = enrollmentDto.CourseId,
                AcceptedBy = enrollmentDto.AcceptedBy,
                PriceCourse = enrollmentDto.PriceCourse,
                NameUser = enrollmentDto.NameUser,
                NameCourse = enrollmentDto.NameCourse,
                EnrolledAt = enrollmentDto.EnrolledAt,
                Status = enrollmentDto.Status
            }).ToList();
        }
        public static Enrollment ToEnrollmentFromCreateDto(this EnrollmentDto enrollmentDto)
        {
            return new Enrollment
            {
                EnrollmentId = Guid.NewGuid().ToString(),
                UserId = enrollmentDto.UserId,
                CourseId = enrollmentDto.CourseId,
                AcceptedBy = enrollmentDto.AcceptedBy,
                PriceCourse = enrollmentDto.PriceCourse,
                TimePayment=enrollmentDto.TimePayment,
                Progress = enrollmentDto.Progress,
                NameUser = enrollmentDto.NameUser,
                NameCourse = enrollmentDto.NameCourse,
                EnrolledAt = enrollmentDto.EnrolledAt,
                Status = enrollmentDto.Status
            };

        }
    }
}