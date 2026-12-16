using System.Data.SqlClient;

namespace PersonalBudgetTracker.Data
{
    public class UserRepository
    {
        public bool ValidateUser(string username, string password)
        {
            string hash = DatabaseHelper.HashPassword(password);
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Users WHERE Username = @User AND PasswordHash = @Hash";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@User", username);
                    cmd.Parameters.AddWithValue("@Hash", hash);
                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
        }
    }
}
