using ElectricVManagement.Repositories.BaoTDQ.Basic;
using ElectricVManagement.Repositories.BaoTDQ.DatabaseContext;
using ElectricVManagement.Repositories.BaoTDQ.Models;
using Microsoft.EntityFrameworkCore;

namespace ElectricVManagement.Repositories.BaoTDQ.Repositories
{
    public class SystemUserAccountRepository : GenericRepository<SystemUserAccount>
    {
        public SystemUserAccountRepository() : base()
        {

        }

        public SystemUserAccountRepository(FA25_PRN232_SE1717_G1_ElectricVehicleManagementContext context) : base(context)
        {


        }

        public async Task<SystemUserAccount> GetUser(string username, string password)
        {
            //return await _context.SystemUserAccounts.FirstOrDefaultAsync(u => u.UserName == userName && u.Password == password && u.IsActive == true);
            return await _context.SystemUserAccounts.FirstOrDefaultAsync(u => u.Email == username && u.Password == password && u.IsActive == true);
            //return await _context.SystemUserAccounts.FirstOrDefaultAsync(u => u.Phone == userName && u.Password == password && u.IsActive == true);
            //return await _context.SystemUserAccounts.FirstOrDefaultAsync(u => u.EmployeeCode == userName && u.Password == password && u.IsActive == true);
            //return await _context.SystemUserAccounts.FirstOrDefaultAsync(u => u.UserName == userName && u.Password == password);
        }
    }
}
