using ElectricVManagement.Repositories.BaoTDQ.Basic;
using ElectricVManagement.Repositories.BaoTDQ.Models;
using Microsoft.EntityFrameworkCore;

namespace ElectricVManagement.Repositories.BaoTDQ.Repositories
{
    public class SalesConsultantBaoTdqRepository : GenericRepository<SalesConsultantBaoTdq>
    {
        public SalesConsultantBaoTdqRepository() : base()
        {

        }

        public async Task<List<SalesConsultantBaoTdq>> GetAll()
        {
            return await base.GetAllAsync();
        }
    }
}
