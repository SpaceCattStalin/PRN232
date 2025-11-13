using ElectricVManagement.Repositories.BaoTDQ.Models;
using ElectricVManagement.Repositories.BaoTDQ.Models.ModelsExtensions;
using ElectricVManagement.Services.BaoTDQ.Interfaces;

namespace ElectricVManagement.GraphQLWebAPI.BaoTDQ.GraphQLs
{
    public class Queries
    {
        private readonly IServiceProviders _serviceProvider;

        public Queries(IServiceProviders serviceProviders)
        {
            _serviceProvider = serviceProviders;
        }

        public async Task<List<CustomersBaoTdq>> GetAllCustomer()
        {
            return await _serviceProvider.CustomerBaoTDQService.GetAllAsync();
        }

        public async Task<CustomersBaoTdq> GetCustomer(int id)
        {
            return await _serviceProvider.CustomerBaoTDQService.GetByIdAsync(id);
        }

        public async Task<PaginationResult<CustomersBaoTdq>> SearchWithPaging(CustomerBaoTdqSearchRequest request)
        {
            return await _serviceProvider.CustomerBaoTDQService.SearchWithPagingAsync(request);
        }

        public async Task<List<SalesConsultantBaoTdq>> GetSales()
        {
            return await _serviceProvider.SalesConsultantBaoTdqService.GetAllAsync();
        }
    }
}
