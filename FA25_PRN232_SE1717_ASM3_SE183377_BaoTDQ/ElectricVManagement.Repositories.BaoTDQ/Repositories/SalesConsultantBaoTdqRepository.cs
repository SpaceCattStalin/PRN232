using ElectricVManagement.Repositories.BaoTDQ.Basic;
using ElectricVManagement.Repositories.BaoTDQ.DatabaseContext;
using ElectricVManagement.Repositories.BaoTDQ.Models;
using Microsoft.EntityFrameworkCore;

namespace ElectricVManagement.Repositories.BaoTDQ.Repositories
{
    public class SalesConsultantBaoTdqRepository : GenericRepository<SalesConsultantBaoTdq>
    {
        public SalesConsultantBaoTdqRepository() : base()
        {

        }
        public SalesConsultantBaoTdqRepository(FA25_PRN232_SE1717_G1_ElectricVehicleManagementContext context) : base(context)
        {

        }

        public async Task<List<SalesConsultantBaoTdq>> GetAll()
        {
            return await base.GetAllAsync();
        }
    }
}
