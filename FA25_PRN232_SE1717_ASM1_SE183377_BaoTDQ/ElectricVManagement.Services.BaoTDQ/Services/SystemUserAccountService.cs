using ElectricVManagement.Repositories.BaoTDQ.Models;
using ElectricVManagement.Repositories.BaoTDQ.Repositories;

namespace ElectricVManagement.Services.BaoTDQ.Services
{
    public class SystemUserAccountService
    {
        private readonly SystemUserAccountRepository _respository;

        public SystemUserAccountService()
        {
            _respository = new SystemUserAccountRepository();
        }

        public async Task<SystemUserAccount> GetUserAccount(string username, string password)
        {
            try
            {
                var user = await _respository.GetUser(username, password);

                return user;
            }
            catch (Exception ex)
            {
                throw new Exception("Error login", ex);
            }
        }
    }
}
