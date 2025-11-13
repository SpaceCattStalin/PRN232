using ElectricVManagement.Repositories.BaoTDQ.Basic;
using ElectricVManagement.Repositories.BaoTDQ.Models;
using Microsoft.EntityFrameworkCore;

namespace ElectricVManagement.Repositories.BaoTDQ.Repositories
{
    public class SystemUserAccountRepository : GenericRepository<SystemUserAccount>
    {
        public SystemUserAccountRepository() : base()
        {

        }

        public async Task<SystemUserAccount> GetUser(string username, string password)
        {
            //return await _context.SystemUserAccounts.FirstOrDefaultAsync(u => u.UserName == username && u.Password == password && u.IsActive == true);
            return await _context.SystemUserAccounts.FirstOrDefaultAsync(u => u.Email == username && u.Password == password && u.IsActive == true);

        }
    }
}
