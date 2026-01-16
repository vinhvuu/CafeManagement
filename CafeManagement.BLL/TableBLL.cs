using CafeManagement.DAL;
using CafeManagement.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CafeManagement.BLL
{
    public class TableBLL
    {
        private readonly TableDAL dal = new TableDAL();

        public Task<List<Table>> GetAllAsync()
            => dal.GetAllAsync();

        public Task UpdateStatusAsync(int tableId, string status)
            => dal.UpdateStatusAsync(tableId, status);
    }
}
