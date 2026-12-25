using System.Data.SqlClient;
using AcademicCommandCenter.DataAccess;

namespace AcademicCommandCenter.BusinessLogic
{
    public class UserService
    {
        public bool RegisterUser(string username, string password)
        {
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

            string query = "INSERT INTO Users (Username, PasswordHash) VALUES (@username, @password)";
            SqlParameter[] parameters = {
                new SqlParameter("@username", username),
                new SqlParameter("@password", hashedPassword)
            };

            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool AuthenticateUser(string username, string password)
        {
            string query = "SELECT PasswordHash FROM Users WHERE Username = @username";
            SqlParameter[] parameters = { new SqlParameter("@username", username) };

            using (SqlDataReader reader = DatabaseHelper.ExecuteReader(query, parameters))
            {
                if (reader.Read())
                {
                    string storedHash = reader["PasswordHash"].ToString();
                    return BCrypt.Net.BCrypt.Verify(password, storedHash);
                }
            }
            return false;
        }

        public int AuthenticateAndGetUserId(string username, string password)
        {
            string query = "SELECT UserID, PasswordHash FROM Users WHERE Username = @username";
            SqlParameter[] parameters = { new SqlParameter("@username", username) };

            using (SqlDataReader reader = DatabaseHelper.ExecuteReader(query, parameters))
            {
                if (reader.Read())
                {
                    string storedHash = reader["PasswordHash"].ToString();
                    if (BCrypt.Net.BCrypt.Verify(password, storedHash))
                    {
                        return (int)reader["UserID"];
                    }
                }
            }
            return -1;
        }

        public bool UpdateUserPoints(int userId, int points)
        {
            string query = "UPDATE Users SET TotalPoints = TotalPoints + @points WHERE UserID = @userId";
            SqlParameter[] parameters = {
                new SqlParameter("@points", points),
                new SqlParameter("@userId", userId)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public int GetUserPoints(int userId)
        {
            string query = "SELECT TotalPoints FROM Users WHERE UserID = @userId";
            SqlParameter[] parameters = { new SqlParameter("@userId", userId) };

            using (SqlDataReader reader = DatabaseHelper.ExecuteReader(query, parameters))
            {
                if (reader.Read())
                {
                    return (int)reader["TotalPoints"];
                }
            }
            return 0;
        }
    }
}