using ElectricVManagement.Repositories.BaoTDQ.Models;
using ElectricVManagement.Repositories.BaoTDQ.Repositories;

namespace ElectricVManagement.Services.BaoTDQ.Services
{
    public class SalesConsultantService
    {
        private readonly SalesConsultantBaoTdqRepository _respository;

        public SalesConsultantService()
        {
            _respository = new SalesConsultantBaoTdqRepository();
        }

        public Task<List<SalesConsultantBaoTdq>> GetAllAsync()
        {
            try
            {
                return _respository.GetAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching Consultants", ex);
            }
        }
    }
}
