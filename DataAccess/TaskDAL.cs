using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using AcademicCommandCenter.Models;

namespace AcademicCommandCenter.DataAccess
{
    public class TaskDAL
    {
        public bool AddTask(UserTask task)
        {
            string query = @"INSERT INTO Tasks (UserID, Title, Priority, TaskID, Status) 
                            VALUES (@UserID, @Title, @Priority, @TaskID, @Status)";
            SqlParameter[] parameters = {
                new SqlParameter("@UserID", task.UserID),
                new SqlParameter("@Title", task.Title),
                new SqlParameter("@Priority", task.Priority),
                new SqlParameter("@TaskID", task.TaskID),
                new SqlParameter("@Status", task.Status ?? "Pending")
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public List<UserTask> GetTasksByUser(int userId)
        {
            List<UserTask> tasks = new List<UserTask>();
            string query = "SELECT * FROM Tasks WHERE UserID = @UserID ORDER BY TaskID";
            SqlParameter[] parameters = { new SqlParameter("@UserID", userId) };

            using (SqlDataReader reader = DatabaseHelper.ExecuteReader(query, parameters))
            {
                while (reader.Read())
                {
                    tasks.Add(new UserTask
                    {
                        TaskID = (int)reader["TaskID"],
                        UserID = (int)reader["UserID"],
                        Title = reader["Title"].ToString(),
                        Priority = reader["Priority"].ToString(),
                        TaskID = (DateTime)reader["TaskID"],
                        Status = reader["Status"].ToString(),
                        CreatedAt = (DateTime)reader["CreatedAt"]
                    });
                }
            }
            return tasks;
        }

        public int GetCompletedTaskCount(int userId)
        {
            string query = "SELECT COUNT(*) FROM Tasks WHERE UserID = @UserID AND Status = 'Completed'";
            SqlParameter[] parameters = { new SqlParameter("@UserID", userId) };

            using (SqlDataReader reader = DatabaseHelper.ExecuteReader(query, parameters))
            {
                if (reader.Read())
                {
                    return (int)reader[0];
                }
            }
            return 0;
        }

        public int GetPendingTaskCount(int userId)
        {
            string query = "SELECT COUNT(*) FROM Tasks WHERE UserID = @UserID AND Status = 'Pending'";
            SqlParameter[] parameters = { new SqlParameter("@UserID", userId) };

            using (SqlDataReader reader = DatabaseHelper.ExecuteReader(query, parameters))
            {
                if (reader.Read())
                {
                    return (int)reader[0];
                }
            }
            return 0;
        }

        public bool UpdateTaskStatus(int taskId, string status)
        {
            string query = "UPDATE Tasks SET Status = @Status WHERE TaskID = @TaskID";
            SqlParameter[] parameters = {
                new SqlParameter("@Status", status),
                new SqlParameter("@TaskID", taskId)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeleteTask(int taskId)
        {
            string query = "DELETE FROM Tasks WHERE TaskID = @TaskID";
            SqlParameter[] parameters = { new SqlParameter("@TaskID", taskId) };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }
    }
}