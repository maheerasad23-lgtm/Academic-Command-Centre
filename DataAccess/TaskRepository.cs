using AcademicCommandCenter.DataAccess;
using AcademicCommandCenter.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

public class TaskRepository
{
    private DbHelper db = new DbHelper();

    public void AddTask(UserTask task)
    {
        using (var conn = db.GetConnection())
        {
            conn.Open();

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Tasks (UserID, Title, Priority, Status, CreatedAt) VALUES (@u,@t,@p,@s,@c)", conn);

            cmd.Parameters.AddWithValue("@u", task.UserID);
            cmd.Parameters.AddWithValue("@t", task.Title);
            cmd.Parameters.AddWithValue("@p", task.Priority);
            cmd.Parameters.AddWithValue("@s", task.Status);
            cmd.Parameters.AddWithValue("@c", task.CreatedAt);

            cmd.ExecuteNonQuery();
        }
    }

    public List<UserTask> GetTasks(int userId)
    {
        List<UserTask> list = new List<UserTask>();

        using (var conn = db.GetConnection())
        {
            conn.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Tasks WHERE UserID=@id", conn);

            cmd.Parameters.AddWithValue("@id", userId);

            var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new UserTask
                {
                    TaskID = (int)reader["TaskID"],
                    UserID = (int)reader["UserID"],
                    Title = reader["Title"].ToString(),
                    Priority = reader["Priority"].ToString(),
                    Status = (bool)reader["Status"],
                    CreatedAt = (DateTime)reader["CreatedAt"]
                });
            }
        }

        return list;
    }

    public void CompleteTask(int id)
    {
        using (var conn = db.GetConnection())
        {
            conn.Open();

            SqlCommand cmd = new SqlCommand(
                "UPDATE Tasks SET Status = 1 WHERE TaskID=@id", conn);

            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}