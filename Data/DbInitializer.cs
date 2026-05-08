using System;
using System.Data.Entity;
using ELearning.Models;

namespace ELearning.Data
{
    public class ELearningInitializer : DropCreateDatabaseIfModelChanges<ELearningContext>
    {
        protected override void Seed(ELearningContext context)
        {
            // Seed Roles
            var studentRole = new Role { RoleName = "Student", Description = "Student Role" };
            var teacherRole = new Role { RoleName = "Teacher", Description = "Teacher Role" };
            var adminRole = new Role { RoleName = "Admin", Description = "Administrator Role" };

            context.Roles.Add(studentRole);
            context.Roles.Add(teacherRole);
            context.Roles.Add(adminRole);
            context.SaveChanges();

            // Seed Subjects
            var subject1 = new Subject
            {
                SubjectName = "Programming Fundamentals",
                Description = "Learn the basics of programming",
                CreatedDate = DateTime.Now
            };

            var subject2 = new Subject
            {
                SubjectName = "Database Systems",
                Description = "Master database design and SQL",
                CreatedDate = DateTime.Now
            };

            var subject3 = new Subject
            {
                SubjectName = "Web Development",
                Description = "Build modern web applications",
                CreatedDate = DateTime.Now
            };

            context.Subjects.Add(subject1);
            context.Subjects.Add(subject2);
            context.Subjects.Add(subject3);
            context.SaveChanges();

            // Seed Teacher
            var teacher = new User
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "teacher@elearning.com",
                PasswordHash = "teacher123", // In production, use hashed password
                RoleId = teacherRole.RoleId,
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            context.Users.Add(teacher);
            context.SaveChanges();

            // Seed Sample Lectures
            var lecture1 = new VideoLecture
            {
                Title = "Introduction to C#",
                SubjectId = subject1.SubjectId,
                TeacherId = teacher.UserId,
                VideoUrl = "https://www.youtube.com/embed/M8fBRKZBkz4",
                IsYouTubeLink = true,
                Description = "Learn the basics of C# programming",
                CreatedDate = DateTime.Now
            };

            context.VideoLectures.Add(lecture1);
            context.SaveChanges();

            base.Seed(context);
        }
    }
}
