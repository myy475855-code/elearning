using System;

namespace ELearning.Models
{
    public class StudentAnswer
    {
        public int AnswerId { get; set; }
        public int AttemptId { get; set; }
        public int QuestionId { get; set; }
        public string SelectedAnswer { get; set; } // A, B, C, D
        public bool IsCorrect { get; set; }
        public DateTime AnsweredDate { get; set; }

        // Navigation properties
        public virtual QuizAttempt QuizAttempt { get; set; }
        public virtual Question Question { get; set; }
    }
}
