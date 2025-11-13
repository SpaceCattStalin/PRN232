using ElectricVManagement.Repositories.BaoTDQ.Models;
using ElectricVManagement.Services.BaoTDQ.Interfaces;

namespace ElectricVManagement.GraphQLWebAPI.BaoTDQ.Mutations
{
    public class Mutations
    {
        private readonly IServiceProviders _serviceProviders;

        public Mutations(IServiceProviders serviceProviders)
        {
            _serviceProviders = serviceProviders;
        }

        public async Task<int> CreateCustomerBaoTdq(CustomersBaoTdq customer)
        {
            return await _serviceProviders.CustomerBaoTDQService.CreateAsync(customer);
        }

        public async Task<int> UpdateCustomerBaoTdq(CustomersBaoTdq customer)
        {
            return await _serviceProviders.CustomerBaoTDQService.UpdateAsync(customer);
        }

        //public async Task<bool> DeleteCustomerBaoTdq(CustomersBaoTdq customer)
        //{
        //    var result = await _serviceProviders.CustomerBaoTDQService.DeleteAsync(customer);

        //    return result;
        //}
        public async Task<bool> DeleteCustomerBaoTdq(int customerId)
        {
            var result = await _serviceProviders.CustomerBaoTDQService.DeleteAsync(customerId);

            return result;
        }
    }
}
