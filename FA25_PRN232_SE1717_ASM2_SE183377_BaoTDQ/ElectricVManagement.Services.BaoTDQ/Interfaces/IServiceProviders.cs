using ElectricVManagement.Services.BaoTDQ.Interface;
using ElectricVManagement.Services.BaoTDQ.Services;

namespace ElectricVManagement.Services.BaoTDQ.Interfaces
{
    public interface IServiceProviders
    {
        ICustomerBaoTdqService CustomerBaoTDQService { get; }
        SalesConsultantService SalesConsultantBaoTdqService { get; }
        SystemUserAccountService SystemUserAccountService { get; }
    }
}
