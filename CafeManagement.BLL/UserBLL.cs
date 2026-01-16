using CafeManagement.DAL;
using CafeManagement.Entities;

namespace CafeManagement.BLL
{
    public class UserBLL
    {
        private UserDAL dal = new UserDAL();

        public Task<User?> Login(string u, string p)
        {
            return dal.LoginAsync(u, p);
        }
    }
}
