using ElectricVManagement.Repositories.BaoTDQ;
using ElectricVManagement.Repositories.BaoTDQ.Interfaces;
using ElectricVManagement.Repositories.BaoTDQ.Models;
using ElectricVManagement.Repositories.BaoTDQ.Repositories;

namespace ElectricVManagement.Services.BaoTDQ.Services
{
    public class SystemUserAccountService
    {
        //private readonly SystemUserAccountRepository _respository;
        private readonly IUnitOfWork _unitOfWork;
        public SystemUserAccountService()
        {
            _unitOfWork = new UnitOfWork();
            //_respository = new SystemUserAccountRepository();
        }

        public async Task<SystemUserAccount> GetUserAccount(string username, string password)
        {
            try
            {
                //var user = await _respository.GetUser(username, password);
                var user = await _unitOfWork.userRepository.GetUser(username, password);

                return user;
            }
            catch (Exception ex)
            {
                throw new Exception("Error login", ex);
            }
        }
    }
}
