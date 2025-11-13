using ElectricVManagement.Repositories.BaoTDQ.Repositories;

namespace ElectricVManagement.Repositories.BaoTDQ.Interfaces
{
    public interface IUnitOfWork
    {
        CustomerBaoTDQRepository customerRepository { get; }
        SalesConsultantBaoTdqRepository salesRepository { get; }
        SystemUserAccountRepository userRepository { get; }

        int SaveChanges();
        Task<int> SaveChangesAsync();
    }
}
