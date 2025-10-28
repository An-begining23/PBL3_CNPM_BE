using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;

using api.Helpers;
using api.Interfaces;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{

    public class EnrollmentRepository : IEnrollmentRepository
    {
        private readonly ApplicationDBContext _context;
        public EnrollmentRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<Enrollment> AddEnrollmentAsync(Enrollment enrollment)
        {
            await _context.Enrollments.AddAsync(enrollment);
            await _context.SaveChangesAsync();
            return enrollment;
        }

        public async Task<Enrollment?> UpdateEnrollmentAsync(Enrollment enrollment)
        {
            var existingEnrollment = await _context.Enrollments.FindAsync(enrollment.EnrollmentId);
            if (existingEnrollment == null)
            {
                return null;
            }

            existingEnrollment.UserId = enrollment.UserId;
            existingEnrollment.CourseId = enrollment.CourseId;
            existingEnrollment.AcceptedBy = enrollment.AcceptedBy;
            existingEnrollment.NameUser = enrollment.NameUser;
            existingEnrollment.NameCourse = enrollment.NameCourse;
            existingEnrollment.course = enrollment.course;
            existingEnrollment.PriceCourse = enrollment.PriceCourse;
            existingEnrollment.EnrolledAt = enrollment.EnrolledAt;
            existingEnrollment.Status = enrollment.Status;
            existingEnrollment.student = enrollment.student;

            _context.Enrollments.Update(existingEnrollment);
            await _context.SaveChangesAsync();
            return existingEnrollment;
        }

        public async Task<Enrollment?> RemoveEnrollmentAsync(string id)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment == null)
            {
                return null;
            }
            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
            return enrollment;
        }

        public async Task<Enrollment?> GetEnrollmentByIdAsync(string id)
        {
            return await _context.Enrollments.FindAsync(id);
        }

        public async Task<List<Enrollment>> GetEnrollmentsByCourseIdAsync(string courseId)
        {
            return await _context.Enrollments
                .Where(e => e.CourseId == courseId)
                .ToListAsync();
        }

        public async Task<List<Enrollment>> GetAcceptedEnrollmentsByStudentIdAsync(string studentId)
        {
            return await _context.Enrollments
                .Where(e => e.UserId == studentId && e.Status == "Accepted")
                .ToListAsync();
        }

        public async Task<List<Enrollment>> GetEnrollmentsByStudentIdAsync(string studentId)
        {
            return await _context.Enrollments
                .Where(e => e.UserId == studentId)
                .ToListAsync();
        }

        public async Task<List<Enrollment>> GetUnAcceptedEnrollmentsByStudentIdAsync(string studentId)
        {
            return await _context.Enrollments
                .Where(e => e.UserId == studentId && e.Status == "Unaccepted")
                .ToListAsync();
        }

        public async Task<List<Enrollment>> GetAcceptedEnrollmentsByCourseIdAsync(string courseId)
        {
            return await _context.Enrollments
                .Where(e => e.CourseId == courseId && e.Status == "Accepted")
                .ToListAsync();
        }

        public async Task<List<Enrollment>> GetUnAcceptedEnrollmentsByCourseIdAsync(string courseId)
        {
            return await _context.Enrollments
                .Where(e => e.CourseId == courseId && e.Status == "Unaccepted")
                .ToListAsync();
        }

        public async Task<List<Enrollment>> GetAllEnrollmentsAsync()
        {
            return await _context.Enrollments.ToListAsync();
        }
    }


}
