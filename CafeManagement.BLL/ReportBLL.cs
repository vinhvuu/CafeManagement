using CafeManagement.DAL;
using System;
using System.Data;
using System.Threading.Tasks;

namespace CafeManagement.BLL
{
    public class ReportBLL
    {
        private readonly ReportDAL dal = new ReportDAL();

        public Task<DataTable> GetRevenueAsync(DateTime from, DateTime to)
        {
            return dal.GetRevenueAsync(from, to);
        }
    }
}
