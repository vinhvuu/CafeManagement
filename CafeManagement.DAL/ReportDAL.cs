using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Threading.Tasks;

namespace CafeManagement.DAL
{
    public class ReportDAL
    {
        public async Task<DataTable> GetRevenueAsync(DateTime from, DateTime to)
        {
            var dt = new DataTable();
            using var conn = DatabaseHelper.GetConnection();
            await conn.OpenAsync();

            string sql = @"
                SELECT 
                    DATE(check_out) AS Ngay,
                    SUM(total_amount) AS DoanhThu
                FROM bills
                WHERE check_out BETWEEN @from AND @to
                GROUP BY DATE(check_out)";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.Add("@from", MySqlDbType.DateTime).Value = from;
            cmd.Parameters.Add("@to", MySqlDbType.DateTime).Value = to;

            using var da = new MySqlDataAdapter(cmd);
            da.Fill(dt);

            return dt;
        }
    }
}
