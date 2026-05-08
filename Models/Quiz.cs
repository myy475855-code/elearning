using System;
using System.Collections.Generic;

namespace ELearning.Models
{
    public class Quiz
    {
        public int QuizId { get; set; }
        public string Title { get; set; }
        public int SubjectId { get; set; }
        public int TeacherId { get; set; }
        public int TotalQuestions { get; set; }
        public int PassingScore { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }

        // Navigation properties
        public virtual Subject Subject { get; set; }
        public virtual User Teacher { get; set; }
        public virtual ICollection<Question> Questions { get; set; } = new List<Question>();
        public virtual ICollection<Result> Results { get; set; } = new List<Result>();
    }
}
