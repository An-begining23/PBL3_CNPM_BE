using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using api.Dtos.Enrollment;
namespace api.Interfaces
{
    public interface IEnrollmentRepository
    {
        Task<Enrollment> AddEnrollmentAsync(Enrollment enrollment);
        Task<Enrollment?> UpdateEnrollmentAsync(Enrollment enrollment);
        Task<Enrollment?> RemoveEnrollmentAsync(string id);
        Task<Enrollment?> GetEnrollmentByIdAsync(string id);
        Task<List<Enrollment>> GetEnrollmentsByCourseIdAsync(string courseId);
        Task<List<Enrollment>> GetAcceptedEnrollmentsByStudentIdAsync(string studentId);
        Task<List<Enrollment>> GetEnrollmentsByStudentIdAsync(string studentId);
        Task<List<Enrollment>> GetUnAcceptedEnrollmentsByStudentIdAsync(string studentId);
        Task<List<Enrollment>> GetAcceptedEnrollmentsByCourseIdAsync(string courseId);
        Task<List<Enrollment>> GetUnAcceptedEnrollmentsByCourseIdAsync(string courseId);
        Task<List<Enrollment>> GetAllEnrollmentsAsync();

    }
}