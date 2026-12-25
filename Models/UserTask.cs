using System;

namespace AcademicCommandCenter.Models
{
    public class UserTask
    {
        public int TaskID { get; set; }
        public int UserID { get; set; }

        public string Title { get; set; }
        public string Priority { get; set; }

        public bool Status { get; set; }   // false = pending, true = done
        public DateTime CreatedAt { get; set; }
    }
}