using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ELearning.Models
{
    public class Result
    {
        [Key]
        public int ResultId { get; set; }

        [ForeignKey("Student")]
        public int StudentId { get; set; }

        [ForeignKey("Quiz")]
        public int QuizId { get; set; }

        [Required]
        public int Score { get; set; }

        [Required]
        public int TotalQuestions { get; set; }

        [Required]
        public decimal Percentage { get; set; }

        [Required]
        public bool IsPassed { get; set; }

        [Required]
        public DateTime AttemptDate { get; set; } = DateTime.Now;

        public DateTime? UpdatedDate { get; set; }

        public virtual User Student { get; set; }
        public virtual Quiz Quiz { get; set; }
    }
}
