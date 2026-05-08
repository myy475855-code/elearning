using System;

namespace ELearning.Models
{
    public class VideoLecture
    {
        public int LectureId { get; set; }
        public string Title { get; set; }
        public int SubjectId { get; set; }
        public int TeacherId { get; set; }
        public string VideoUrl { get; set; }
        public bool IsYouTubeLink { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }

        // Navigation properties
        public virtual Subject Subject { get; set; }
        public virtual User Teacher { get; set; }
    }
}
