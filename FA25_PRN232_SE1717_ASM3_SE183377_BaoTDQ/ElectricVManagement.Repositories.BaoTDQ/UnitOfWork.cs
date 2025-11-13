using ElectricVManagement.Repositories.BaoTDQ.DatabaseContext;
using ElectricVManagement.Repositories.BaoTDQ.Interfaces;
using ElectricVManagement.Repositories.BaoTDQ.Repositories;

namespace ElectricVManagement.Repositories.BaoTDQ
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly FA25_PRN232_SE1717_G1_ElectricVehicleManagementContext _context;
        private readonly CustomerBaoTDQRepository _customerBaoTDQRepository;
        private readonly SalesConsultantBaoTdqRepository _salesConsultantBaoTdqRepository;
        private readonly SystemUserAccountRepository _systemUserAccountRepository;
        public UnitOfWork()
        {
            _context ??= new FA25_PRN232_SE1717_G1_ElectricVehicleManagementContext();
        }

        public CustomerBaoTDQRepository customerRepository
        {
            get { return _customerBaoTDQRepository ?? new CustomerBaoTDQRepository(_context); }
        }


        public SalesConsultantBaoTdqRepository salesRepository
        {
            get { return _salesConsultantBaoTdqRepository ?? new SalesConsultantBaoTdqRepository(_context); }
        }

        public SystemUserAccountRepository userRepository
        {
            get { return _systemUserAccountRepository ?? new SystemUserAccountRepository(_context); }
        }

        public int SaveChanges()
        {
            int result = -1;

            using (var dbContextTransaction = _context.Database.BeginTransaction())
            {
                try
                {
                    result = _context.SaveChanges();
                    dbContextTransaction.Commit();
                }
                catch (Exception)
                {
                    result = -1;
                    dbContextTransaction.Rollback();
                }
            }

            return result;
        }

        public async Task<int> SaveChangesAsync()
        {
            int result = -1;

            using (var dbContextTransaction = _context.Database.BeginTransaction())
            {
                try
                {
                    result = await _context.SaveChangesAsync();
                    dbContextTransaction.Commit();
                }
                catch (Exception)
                {
                    result = -1;
                    dbContextTransaction.Rollback();
                }
            }

            return result;
        }
    }
}
