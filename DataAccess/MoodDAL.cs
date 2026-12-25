using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using AcademicCommandCenter.Models;

namespace AcademicCommandCenter.DataAccess
{
    public class MoodDAL
    {
        public bool LogMood(MoodLog mood)
        {
            string query = @"INSERT INTO MoodLogs (UserID, Mood, Note, LogDate) 
                            VALUES (@UserID, @Mood, @Note, @LogDate)";
            SqlParameter[] parameters = {
                new SqlParameter("@UserID", mood.UserID),
                new SqlParameter("@Mood", mood.Mood),
                new SqlParameter("@Note", mood.Note ?? ""),
                new SqlParameter("@LogDate", DateTime.Today)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public List<MoodLog> GetMoodHistory(int userId)
        {
            List<MoodLog> moods = new List<MoodLog>();
            string query = "SELECT * FROM MoodLogs WHERE UserID = @UserID ORDER BY LogDate DESC";
            SqlParameter[] parameters = { new SqlParameter("@UserID", userId) };

            using (SqlDataReader reader = DatabaseHelper.ExecuteReader(query, parameters))
            {
                while (reader.Read())
                {
                    moods.Add(new MoodLog
                    {
                        MoodID = (int)reader["MoodID"],
                        UserID = (int)reader["UserID"],
                        Mood = reader["Mood"].ToString(),
                        Note = reader["Note"].ToString(),
                        LogDate = (DateTime)reader["LogDate"]
                    });
                }
            }
            return moods;
        }
    }
}