using CafeManagement.DAL;
using CafeManagement.Entities;

namespace CafeManagement.BLL
{
    public class DrinkBLL
    {
        private DrinkDAL dal = new DrinkDAL();

        public Task<List<Drink>> GetAll() => dal.GetAllAsync();
        public Task Add(Drink d) => dal.AddAsync(d);
    }
}
