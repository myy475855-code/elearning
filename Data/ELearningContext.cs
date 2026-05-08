using System.Data.Entity;
using ELearning.Models;

namespace ELearning.Data
{
    public class ELearningContext : DbContext
    {
        public ELearningContext() : base("name=ELearningContext")
        {
            Database.CreateIfNotExists();
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<VideoLecture> VideoLectures { get; set; }
        public DbSet<StudyMaterial> StudyMaterials { get; set; }
        public DbSet<Quiz> Quizzes { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Result> Results { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<VideoLecture>()
                .HasRequired(v => v.Subject)
                .WithMany(s => s.VideoLectures)
                .HasForeignKey(v => v.SubjectId);

            modelBuilder.Entity<VideoLecture>()
                .HasRequired(v => v.Teacher)
                .WithMany()
                .HasForeignKey(v => v.TeacherId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<StudyMaterial>()
                .HasRequired(m => m.Subject)
                .WithMany(s => s.StudyMaterials)
                .HasForeignKey(m => m.SubjectId);

            modelBuilder.Entity<StudyMaterial>()
                .HasRequired(m => m.Teacher)
                .WithMany()
                .HasForeignKey(m => m.TeacherId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Quiz>()
                .HasRequired(q => q.Subject)
                .WithMany(s => s.Quizzes)
                .HasForeignKey(q => q.SubjectId);

            modelBuilder.Entity<Quiz>()
                .HasRequired(q => q.Teacher)
                .WithMany()
                .HasForeignKey(q => q.TeacherId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Question>()
                .HasRequired(q => q.Quiz)
                .WithMany(q => q.Questions)
                .HasForeignKey(q => q.QuizId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<Result>()
                .HasRequired(r => r.Student)
                .WithMany()
                .HasForeignKey(r => r.StudentId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Result>()
                .HasRequired(r => r.Quiz)
                .WithMany(q => q.Results)
                .HasForeignKey(r => r.QuizId)
                .WillCascadeOnDelete(true);
        }
    }
}
