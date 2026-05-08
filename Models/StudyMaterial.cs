using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ELearning.Models
{
    public class StudyMaterial
    {
        [Key]
        public int MaterialId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [ForeignKey("Subject")]
        public int SubjectId { get; set; }

        [ForeignKey("Teacher")]
        public int TeacherId { get; set; }

        [Required]
        [StringLength(500)]
        public string FilePath { get; set; }

        [Required]
        [StringLength(50)]
        public string FileType { get; set; } // PDF, DOC, DOCX

        [StringLength(1000)]
        public string Description { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? UpdatedDate { get; set; }

        public virtual Subject Subject { get; set; }
        public virtual User Teacher { get; set; }
    }
}
