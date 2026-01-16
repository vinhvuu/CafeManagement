using CafeManagement.DAL;
using CafeManagement.Entities;
using MySql.Data.MySqlClient;

namespace CafeManagement.BLL
{
    public class BillBLL
    {
        private readonly BillDAL billDAL = new BillDAL();
        private readonly BillDetailDAL detailDAL = new BillDetailDAL();

        public async Task<int> CreateBillAsync(
            Bill bill,
            List<BillDetail> details)
        {
            using var conn = DatabaseHelper.GetConnection();
            await conn.OpenAsync();
            using var tran = await conn.BeginTransactionAsync();

            try
            {
                int billId = await billDAL.InsertAsync(
                    bill, conn, (MySqlTransaction)tran);

                foreach (var d in details)
                {
                    d.BillId = billId;
                    await detailDAL.InsertAsync(
                        d, conn, (MySqlTransaction)tran);
                }

                await tran.CommitAsync();
                return billId;
            }
            catch
            {
                await tran.RollbackAsync();
                throw;
            }
        }
    }
}
