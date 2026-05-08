using System;

namespace ELearning.Models
{
    public class Result
    {
        public int ResultId { get; set; }
        public int StudentId { get; set; }
        public int QuizId { get; set; }
        public int Score { get; set; }
        public int TotalQuestions { get; set; }
        public decimal Percentage { get; set; }
        public bool IsPassed { get; set; }
        public DateTime AttemptDate { get; set; }
        public DateTime UpdatedDate { get; set; }

        // Navigation properties
        public virtual User Student { get; set; }
        public virtual Quiz Quiz { get; set; }
    }
}
