using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace ELearning.Models
{
    public class Subject
    {
        [Key]
        public int SubjectId { get; set; }

        [Required]
        [StringLength(100)]
        public string SubjectName { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public virtual ICollection<VideoLecture> VideoLectures { get; set; } = new List<VideoLecture>();
        public virtual ICollection<StudyMaterial> StudyMaterials { get; set; } = new List<StudyMaterial>();
        public virtual ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
    }
}
