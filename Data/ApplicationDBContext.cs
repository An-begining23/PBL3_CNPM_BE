using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using api.Models;
using api.Dtos.Enrollment;
using api.Dtos.User;
using api.Dtos.Course;

using api.Dtos.Review;
using api.Helpers;
using api.Dtos;
using api.Mappers;
namespace api.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> dbContextOptions) : base(dbContextOptions)
        {
        }

        public DbSet<AdminContent> AdminContents { get; set; } = null!;
        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<AdminUser> AdminUser { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Bill> Bills { get; set; } = null!;
        public DbSet<Course> Courses { get; set; } = null!;
        public DbSet<Lesson> Lessons { get; set; } = null!;
        public DbSet<Review> Reviews { get; set; } = null!;
        public DbSet<Question> Questions { get; set; } = null!;
        public DbSet<Answer> Answers { get; set; } = null!;
        public DbSet<Quizz> Quizzes { get; set; } = null!;
        public DbSet<MarkLesson> MarkLessons { get; set; } = null!;
        public DbSet<MarkQuizz> MarkQuizzes { get; set; } = null!;
        public DbSet<Options> Options { get; set; } = null!;

        public DbSet<AnswerOfUser> AnswerOfUsers { get; set; } = null!;
        // public DbSet<Quizz> Quizzes { get; set; } = null!;
        // public DbSet<MarkLesson> MarkLessons { get; set; } = null!;

        public DbSet<Lesson> Lesson { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Cấu hình Answer và AnswerOfUser
            modelBuilder.Entity<Answer>()
                .HasKey(a => a.AnswerId);

            modelBuilder.Entity<Answer>()
                .HasMany(a => a.ListAnswerOfUser) // Một Answer có nhiều AnswerOfUser
                .WithOne(aou => aou.Answer) // Một AnswerOfUser thuộc về một Answer
                .HasForeignKey(aou => aou.AnswerId)
                .OnDelete(DeleteBehavior.Cascade); // Không xóa cascade

            modelBuilder.Entity<AnswerOfUser>()
                .HasKey(aou => aou.AnswerOfUserId); // Đảm bảo AnswerOfUserId là khóa chính duy nhất
                                                    // Không xóa cascade
                                                    // Cấu hình mối quan hệ giữa Answer và AnswerOfUser
            modelBuilder.Entity<AnswerOfUser>()
                .HasOne(aou => aou.Answer)  // AnswerOfUser thuộc về một Answer
                .WithMany(a => a.ListAnswerOfUser)  // Một Answer có nhiều AnswerOfUser
                .HasForeignKey(aou => aou.AnswerId)
                .OnDelete(DeleteBehavior.NoAction);  // Không xóa cascade

            modelBuilder.Entity<AnswerOfUser>()
                .HasOne(aou => aou.Question) // Một AnswerOfUser thuộc về một Question
                .WithMany(q => q.AnswerOfUsers) // Một Question có nhiều AnswerOfUser
                .HasForeignKey(aou => aou.QuestionId)
                .OnDelete(DeleteBehavior.NoAction); // Không xóa cascade

            base.OnModelCreating(modelBuilder);
            // Cấu hình Question và Quizz
            modelBuilder.Entity<Question>()
                .HasKey(q => q.QuestionId);

            modelBuilder.Entity<Question>()
                .HasOne(q => q.Quizz) // Một Question thuộc về một Quizz
                .WithMany(qz => qz.Questions) // Một Quizz có nhiều Question
                .HasForeignKey(q => q.QuizzId)
                .OnDelete(DeleteBehavior.NoAction); // Không xóa cascade

            // Cấu hình Question và Options
            modelBuilder.Entity<Options>()
                .HasKey(o => o.OptionId);

            modelBuilder.Entity<Options>()
                .HasOne(o => o.Question) // Một Option thuộc về một Question
                .WithMany(q => q.ListOptions) // Một Question có nhiều Options
                .HasForeignKey(o => o.QuestionId)
                .OnDelete(DeleteBehavior.NoAction); // Không xóa cascade

            // Cấu hình Quizz
            modelBuilder.Entity<Quizz>()
                .HasKey(q => q.QuizzId);

            modelBuilder.Entity<Quizz>()
                .HasMany(q => q.Questions) // Một Quizz có nhiều Question
                .WithOne(q => q.Quizz) // Một Question thuộc về một Quizz
                .HasForeignKey(q => q.QuizzId)
                .OnDelete(DeleteBehavior.NoAction); // Không xóa cascade

            // Cấu hình User và Enrollment
            modelBuilder.Entity<Enrollment>()
                .HasKey(e => e.EnrollmentId);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.student) // Một Enrollment thuộc về một Student
                .WithMany(s => s.Enrollments) // Một Student có nhiều Enrollment
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict); // Không xóa cascade

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.course) // Một Enrollment thuộc về một Course
                .WithMany(c => c.Enrollments) // Một Course có nhiều Enrollment
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade); // Xóa cascade khi xóa Course

            // Cấu hình Review
            modelBuilder.Entity<Review>()
                .HasKey(r => r.ReviewId);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Student) // Một Review thuộc về một Student
                .WithMany(s => s.Reviews) // Một Student có nhiều Review
                .HasForeignKey(r => r.StudentId)
                .OnDelete(DeleteBehavior.Restrict); // Không xóa cascade

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Course) // Một Review thuộc về một Course
                .WithMany(c => c.Reviews) // Một Course có nhiều Review
                .HasForeignKey(r => r.CourseId)
                .OnDelete(DeleteBehavior.Cascade); // Xóa cascade khi xóa Course

            // Cấu hình Lesson và Course
            modelBuilder.Entity<Lesson>()
                .HasKey(l => l.LessonId);

            modelBuilder.Entity<Lesson>()
                .HasOne(l => l.Course) // Một Lesson thuộc về một Course
                .WithMany(c => c.Lessons) // Một Course có nhiều Lesson
                .HasForeignKey(l => l.CourseId)
                .OnDelete(DeleteBehavior.Cascade); // Xóa cascade khi xóa Course

            // Cấu hình User
            // modelBuilder.Entity<User>()
            //     .HasDiscriminator<string>("Role")
            //     .HasValue<User>("user")
            //     .HasValue<AdminContent>("admin")
            //     .HasValue<AdminUser>("adminuser")
            //     .HasValue<Student>("student");
            modelBuilder.Entity<Student>()
    .Property(s => s.Role)
    .ValueGeneratedNever();
            modelBuilder.Entity<User>()
                .Property(u => u.Role)
                .HasMaxLength(50)
                .IsRequired();
            // Mối quan hệ giữa MarkLesson và Lesson
            modelBuilder.Entity<MarkLesson>()
                .HasOne(ml => ml.Lesson)
                .WithMany(l => l.MarkLessons)
                .HasForeignKey(ml => ml.LessonId)
                .OnDelete(DeleteBehavior.Cascade);  // Cấm xóa bài học nếu có bản ghi MarkLesson

            // Mối quan hệ giữa MarkLesson và User (StudentId)
            modelBuilder.Entity<MarkLesson>()
                .HasOne(ml => ml.Student)
                .WithMany(u => u.MarkLessons)
                .HasForeignKey(ml => ml.StudentId)
                .OnDelete(DeleteBehavior.Cascade);  // Cấm xóa người dùng nếu có bản ghi MarkLesson

            base.OnModelCreating(modelBuilder);
        }
    }
}