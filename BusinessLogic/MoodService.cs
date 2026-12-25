using System.Collections.Generic;
using AcademicCommandCenter.Models;
using AcademicCommandCenter.DataAccess;

namespace AcademicCommandCenter.BusinessLogic
{
    public class MoodService
    {
        private MoodDAL moodDAL = new MoodDAL();

        public bool LogMood(int userId, string mood, string note)
        {
            MoodLog moodLog = new MoodLog
            {
                UserID = userId,
                Mood = mood,
                Note = note,
                LogDate = System.DateTime.Today
            };
            return moodDAL.LogMood(moodLog);
        }

        public List<MoodLog> GetMoodHistory(int userId)
        {
            return moodDAL.GetMoodHistory(userId);
        }

        public string GetRecommendation(string mood, int pendingTasks)
        {
            if (mood == "Stressed" && pendingTasks > 3)
            {
                return "💡 You have several pending tasks and feeling stressed. Try a 5-minute meditation break!";
            }
            else if (mood == "Sad")
            {
                return "💡 Take a moment for self-care. You're doing great!";
            }
            else if (mood == "Energetic" && pendingTasks > 0)
            {
                return "💡 Great energy! Perfect time to tackle those pending tasks!";
            }
            else if (pendingTasks == 0)
            {
                return "💡 All tasks completed! Great job! Take some time to relax.";
            }
            return "💡 Keep going! You've got this!";
        }
    }
}