using ElectricVManagement.Services.BaoTDQ.Interface;
using ElectricVManagement.Services.BaoTDQ.Interfaces;
using ElectricVManagement.Services.BaoTDQ.Services;

namespace ElectricVManagement.Services.BaoTDQ
{
    public class ServiceProviders : IServiceProviders
    {
        private readonly CustomerBaoTdqService _customerBaoTdqService;
        private readonly SalesConsultantService _salesConsultantService;
        private readonly SystemUserAccountService _systemUserAccountService;

        //public ServiceProviders(CustomerBaoTdqService customerBaoTdqService, SalesConsultantService salesConsultantService, SystemUserAccountService systemUserAccountService)
        //{
        //    _customerBaoTdqService = customerBaoTdqService;
        //    _salesConsultantService = salesConsultantService;
        //    _systemUserAccountService = systemUserAccountService;
        //}

        public SalesConsultantService SalesConsultantBaoTdqService
        {
            get { return _salesConsultantService ?? new SalesConsultantService(); }
        }

        public SystemUserAccountService SystemUserAccountService
        {
            get { return _systemUserAccountService ?? new SystemUserAccountService(); }
        }

        ICustomerBaoTdqService IServiceProviders.CustomerBaoTDQService
        {
            get { return _customerBaoTdqService ?? new CustomerBaoTdqService(); }
        }
    }
}
