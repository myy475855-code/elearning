using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ELearning.Models
{
    public class VideoLecture
    {
        [Key]
        public int LectureId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [ForeignKey("Subject")]
        public int SubjectId { get; set; }

        [ForeignKey("Teacher")]
        public int TeacherId { get; set; }

        [Required]
        [StringLength(500)]
        public string VideoUrl { get; set; }

        [Required]
        public bool IsYouTubeLink { get; set; } = false;

        [StringLength(1000)]
        public string Description { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? UpdatedDate { get; set; }

        public virtual Subject Subject { get; set; }
        public virtual User Teacher { get; set; }
    }
}
