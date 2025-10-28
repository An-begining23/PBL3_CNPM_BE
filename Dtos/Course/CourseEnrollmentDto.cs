using System;
using System.Collections.Generic;
using api.Models;
using api.Dtos.Course;
using api.Dtos.Enrollment;
namespace api.Dtos.Course
{
    public class CourseEnrollmentDTO
    {
        public CourseDto? Course { get; set; }
        public EnrollmentDto? Enrollment { get; set; }
    }
}
