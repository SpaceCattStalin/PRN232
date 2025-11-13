using ElectricVManagement.Repositories.BaoTDQ;
using ElectricVManagement.Repositories.BaoTDQ.Interfaces;
using ElectricVManagement.Repositories.BaoTDQ.Models;
using ElectricVManagement.Repositories.BaoTDQ.Repositories;

namespace ElectricVManagement.Services.BaoTDQ.Services
{
    public class SalesConsultantService
    {
        //private readonly SalesConsultantBaoTdqRepository _respository;
        private readonly IUnitOfWork _unitOfWork;
        public SalesConsultantService()
        {
            // _respository = new SalesConsultantBaoTdqRepository();
            _unitOfWork = new UnitOfWork();
        }

        public Task<List<SalesConsultantBaoTdq>> GetAllAsync()
        {
            try
            {
                return _unitOfWork.salesRepository.GetAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching Consultants", ex);
            }
        }

        public Task<SalesConsultantBaoTdq> GetByIdAsync(int id)
        {
            try
            {
                return _unitOfWork.salesRepository.GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
