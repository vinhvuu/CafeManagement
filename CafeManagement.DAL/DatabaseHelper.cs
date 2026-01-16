using MySql.Data.MySqlClient;

namespace CafeManagement.DAL
{
    public class DatabaseHelper
    {
        private static string connectionString =
            "Server=localhost;Database=cafe_management;Uid=root;Pwd=Vinhmaxdz192005@;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
