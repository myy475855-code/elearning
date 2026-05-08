using System;
using System.Collections.Generic;

namespace ELearning.Models
{
    public class QuizAttempt
    {
        public int AttemptId { get; set; }
        public int StudentId { get; set; }
        public int QuizId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public bool IsSubmitted { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation properties
        public virtual User Student { get; set; }
        public virtual Quiz Quiz { get; set; }
        public virtual ICollection<StudentAnswer> StudentAnswers { get; set; } = new List<StudentAnswer>();
    }
}
