using System;

namespace ELearning.Models
{
    public class StudyMaterial
    {
        public int MaterialId { get; set; }
        public string Title { get; set; }
        public int SubjectId { get; set; }
        public int TeacherId { get; set; }
        public string FilePath { get; set; }
        public string FileType { get; set; } // PDF, DOC, DOCX
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }

        // Navigation properties
        public virtual Subject Subject { get; set; }
        public virtual User Teacher { get; set; }
    }
}
