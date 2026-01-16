using CafeManagement.Entities;
using MySql.Data.MySqlClient;
using System.Data;

namespace CafeManagement.DAL
{
    public class UserDAL
    {
        public async Task<User?> LoginAsync(string username, string password)
        {
            using var conn = DatabaseHelper.GetConnection();
            await conn.OpenAsync();

            string sql = "SELECT * FROM users WHERE username=@u AND password=@p";
            var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", password);

            using var rd = await cmd.ExecuteReaderAsync();
            if (await rd.ReadAsync())
            {
                return new User
                {
                    UserId = rd.GetInt32("user_id"),
                    Username = rd.GetString("username"),
                    Role = rd.GetString("role")
                };
            }
            return null;
        }
    }
}
