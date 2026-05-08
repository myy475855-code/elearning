using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ELearning.Models
{
    public class Question
    {
        [Key]
        public int QuestionId { get; set; }

        [ForeignKey("Quiz")]
        public int QuizId { get; set; }

        [Required]
        [StringLength(500)]
        public string QuestionText { get; set; }

        [Required]
        [StringLength(300)]
        public string OptionA { get; set; }

        [Required]
        [StringLength(300)]
        public string OptionB { get; set; }

        [Required]
        [StringLength(300)]
        public string OptionC { get; set; }

        [Required]
        [StringLength(300)]
        public string OptionD { get; set; }

        [Required]
        [StringLength(1)]
        public string CorrectAnswer { get; set; } // A, B, C, D

        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public virtual Quiz Quiz { get; set; }
    }
}
