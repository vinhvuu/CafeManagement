using CafeManagement.Entities;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace CafeManagement.DAL
{
    public class TableDAL
    {
        // Lấy danh sách bàn
        public async Task<List<Table>> GetAllAsync()
        {
            var list = new List<Table>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                await conn.OpenAsync();

                string sql = "SELECT table_id, table_name, status FROM tables";
                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new Table
                        {
                            TableId = reader.GetInt32("table_id"),
                            TableName = reader.GetString("table_name"),
                            Status = reader.GetString("status")
                        });
                    }
                }
            }
            return list;
        }

        // Cập nhật trạng thái bàn
        public async Task UpdateStatusAsync(int tableId, string status)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                await conn.OpenAsync();

                string sql = "UPDATE tables SET status = @status WHERE table_id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@id", tableId);
                    await cmd.ExecuteNonQueryAsync();
                }
            }
        }
    }
}
