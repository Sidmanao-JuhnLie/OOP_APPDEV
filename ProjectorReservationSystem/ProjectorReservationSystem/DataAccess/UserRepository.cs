using Microsoft.Data.SqlClient;
using ProjectorReservationSystem.Models;

namespace ProjectorReservationSystem.DataAccess
{
    public class UserRepository
    {
        // CREATE: returns false if the email already exists
        public bool Register(User user)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            var check = new SqlCommand("SELECT COUNT(*) FROM tbl_users WHERE Email = @email", conn);
            check.Parameters.AddWithValue("@email", user.Email);
            if ((int)check.ExecuteScalar() > 0) return false;

            var cmd = new SqlCommand(
                "INSERT INTO tbl_users (FullName, Email, Password, Role) VALUES (@name, @email, @pass, 'User')", conn);
            cmd.Parameters.AddWithValue("@name", user.FullName);
            cmd.Parameters.AddWithValue("@email", user.Email);
            cmd.Parameters.AddWithValue("@pass", user.Password);
            cmd.ExecuteNonQuery();
            return true;
        }

        // READ: returns the user, or null if email/password is wrong
        public User? Login(string email, string password)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            var cmd = new SqlCommand(
                "SELECT Id, FullName, Email, Password, Role FROM tbl_users WHERE Email = @email AND Password = @pass", conn);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@pass", password);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;    

            return new User
            {
                Id = (int)reader["Id"],
                FullName = (string)reader["FullName"],
                Email = (string)reader["Email"],
                Password = (string)reader["Password"],
                Role = (string)reader["Role"]
            };
        }
    }
}