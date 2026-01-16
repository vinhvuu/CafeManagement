using CafeManagement.Entities;
using MySql.Data.MySqlClient;
using System.Threading.Tasks;

namespace CafeManagement.DAL
{
    public class BillDetailDAL
    {
        public async Task InsertAsync(
            BillDetail detail,
            MySqlConnection conn,
            MySqlTransaction trans)
        {
            string sql = @"INSERT INTO bill_details
                           (bill_id, drink_id, quantity, price)
                           VALUES
                           (@billId, @drinkId, @qty, @price)";

            using var cmd = new MySqlCommand(sql, conn, trans);
            cmd.Parameters.AddWithValue("@billId", detail.BillId);
            cmd.Parameters.AddWithValue("@drinkId", detail.DrinkId);
            cmd.Parameters.AddWithValue("@qty", detail.Quantity);
            cmd.Parameters.AddWithValue("@price", detail.Price);

            await cmd.ExecuteNonQueryAsync();
        }
    }
}
