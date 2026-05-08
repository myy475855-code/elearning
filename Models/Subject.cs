using System;
using System.Collections.Generic;

namespace ELearning.Models
{
    public class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation properties
        public virtual ICollection<VideoLecture> VideoLectures { get; set; } = new List<VideoLecture>();
        public virtual ICollection<StudyMaterial> StudyMaterials { get; set; } = new List<StudyMaterial>();
        public virtual ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
    }
}
