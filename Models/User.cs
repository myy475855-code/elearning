using System;
using System.Collections.Generic;

namespace ELearning.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public int RoleId { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }

        // Navigation properties
        public virtual Role Role { get; set; }
        public virtual ICollection<VideoLecture> VideoLectures { get; set; } = new List<VideoLecture>();
        public virtual ICollection<StudyMaterial> StudyMaterials { get; set; } = new List<StudyMaterial>();
        public virtual ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
        public virtual ICollection<Result> Results { get; set; } = new List<Result>();
    }
}
