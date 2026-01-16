using CafeManagement.Entities;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace CafeManagement.DAL
{
    public class BillDetailDAL
    {
        // =========================
        // INSERT CHI TIẾT HÓA ĐƠN
        // =========================
        public async Task InsertAsync(
            BillDetail detail,
            MySqlConnection conn,
            MySqlTransaction tran)
        {
            string sql = @"
                INSERT INTO bill_details(bill_id, drink_id, quantity, price)
                VALUES(@billId, @drinkId, @qty, @price)";

            using var cmd = new MySqlCommand(sql, conn, tran);
            cmd.Parameters.AddWithValue("@billId", detail.BillId);
            cmd.Parameters.AddWithValue("@drinkId", detail.DrinkId);
            cmd.Parameters.AddWithValue("@qty", detail.Quantity);
            cmd.Parameters.AddWithValue("@price", detail.Price);

            await cmd.ExecuteNonQueryAsync();
        }

        // =========================
        // 🔥 HÀM BỊ THIẾU → GÂY TOÀN BỘ LỖI
        // =========================
        public async Task<List<BillDetail>> GetByBillIdAsync(int billId)
        {
            var list = new List<BillDetail>();

            using var conn = DatabaseHelper.GetConnection();
            await conn.OpenAsync();

            string sql = @"
                SELECT 
                    bd.bill_detail_id,
                    d.drink_name,
                    bd.quantity,
                    bd.price
                FROM bill_details bd
                JOIN drinks d ON bd.drink_id = d.drink_id
                WHERE bd.bill_id = @id";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", billId);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new BillDetail
                {
                    BillDetailId = reader.GetInt32("bill_detail_id"),
                    DrinkName = reader.GetString("drink_name"),
                    Quantity = reader.GetInt32("quantity"),
                    Price = reader.GetDecimal("price")
                });
            }

            return list;
        }
    }
}
