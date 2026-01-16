using CafeManagement.Entities;
using MySql.Data.MySqlClient;
using System.Data;

namespace CafeManagement.DAL
{
    public class DrinkDAL
    {
        public async Task<List<Drink>> GetAllAsync()
        {
            var list = new List<Drink>();
            using var conn = DatabaseHelper.GetConnection();
            await conn.OpenAsync();

            var cmd = new MySqlCommand("SELECT * FROM drinks", conn);
            using var rd = await cmd.ExecuteReaderAsync();

            while (await rd.ReadAsync())
            {
                list.Add(new Drink
                {
                    DrinkId = rd.GetInt32("drink_id"),
                    DrinkName = rd.GetString("drink_name"),
                    Category = rd.GetString("category"),
                    Price = rd.GetDecimal("price")
                });
            }
            return list;
        }

        public async Task AddAsync(Drink d)
        {
            using var conn = DatabaseHelper.GetConnection();
            await conn.OpenAsync();

            var cmd = new MySqlCommand(
                "INSERT INTO drinks(drink_name,category,price) VALUES(@n,@c,@p)", conn);
            cmd.Parameters.AddWithValue("@n", d.DrinkName);
            cmd.Parameters.AddWithValue("@c", d.Category);
            cmd.Parameters.AddWithValue("@p", d.Price);

            await cmd.ExecuteNonQueryAsync();
        }
    }
}
