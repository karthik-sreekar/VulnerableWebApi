using System.Data.SqlClient;
namespace VulnerableWebApi.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString =
            "Server=localhost;Database=TestDB;User Id=sa;Password=SuperSecretPassword123!";

        public bool UserExists(string username, string password)
        {
            // Insecure: SQL Injection vulnerability
            string query =
                "SELECT * FROM Users WHERE Username = '" + username + "' AND Password = '" + password + "'";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                return reader.HasRows;
            }
        }
    }
}
