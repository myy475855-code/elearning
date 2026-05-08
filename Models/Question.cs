using System;

namespace ELearning.Models
{
    public class Question
    {
        public int QuestionId { get; set; }
        public int QuizId { get; set; }
        public string QuestionText { get; set; }
        public string OptionA { get; set; }
        public string OptionB { get; set; }
        public string OptionC { get; set; }
        public string OptionD { get; set; }
        public string CorrectAnswer { get; set; } // A, B, C, D
        public DateTime CreatedDate { get; set; }

        // Navigation properties
        public virtual Quiz Quiz { get; set; }
    }
}
