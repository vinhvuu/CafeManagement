using CafeManagement.Entities;
using MySql.Data.MySqlClient;

namespace CafeManagement.DAL
{
    public class BillDAL
    {
        public async Task<int> InsertAsync(
            Bill bill,
            MySqlConnection conn,
            MySqlTransaction tran)
        {
            string sql = @"
                INSERT INTO bills(table_id, total_amount, check_out)
                VALUES(@tableId, @total, NOW());
                SELECT LAST_INSERT_ID();";

            using var cmd = new MySqlCommand(sql, conn, tran);
            cmd.Parameters.AddWithValue("@tableId", bill.TableId);
            cmd.Parameters.AddWithValue("@total", bill.TotalAmount);

            return Convert.ToInt32(await cmd.ExecuteScalarAsync());
        }
    }
}
