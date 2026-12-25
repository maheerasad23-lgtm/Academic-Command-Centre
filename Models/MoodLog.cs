using System;

namespace AcademicCommandCenter.Models
{
    public class MoodLog
    {
        public int MoodID { get; set; }
        public int UserID { get; set; }

        public string Mood { get; set; }
        public string Note { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}