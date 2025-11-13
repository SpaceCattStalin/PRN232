using ElectricVManagement.Repositories.BaoTDQ.Models;
using ElectricVManagement.Repositories.BaoTDQ.Models.ModelsExtensions;
using ElectricVManagement.Repositories.BaoTDQ.Repositories;
using ElectricVManagement.Services.BaoTDQ.Interface;

namespace ElectricVManagement.Services.BaoTDQ.Services
{
    public class CustomerBaoTdqService : ICustomerBaoTdqService
    {
        private readonly CustomerBaoTDQRepository _customerBaoTdqRepository;

        public CustomerBaoTdqService()
        {
            _customerBaoTdqRepository = new CustomerBaoTDQRepository();
        }

        public async Task<int> CreateAsync(CustomersBaoTdq customer)
        {
            customer.CreatedAt = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            return await _customerBaoTdqRepository.CreateAsync(customer);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var customer = await _customerBaoTdqRepository.GetByIdAsync(id);

            return await _customerBaoTdqRepository.RemoveAsync(customer);
        }

        public async Task<List<CustomersBaoTdq>> GetAllAsync()
        {
            return await _customerBaoTdqRepository.GetAllCustomers();
        }

        public async Task<CustomersBaoTdq> GetByIdAsync(int id)
        {
            return await _customerBaoTdqRepository.GetCustomerWithConsultant(id);
        }

        public async Task<List<CustomersBaoTdq>> SearchWithNoPagingAsync(CustomerBaoTdqSearchRequest searchRequest)
        {
            try
            {
                var result = await _customerBaoTdqRepository.SearchAsync(
                    String.IsNullOrEmpty(searchRequest.FullName) ? null : searchRequest.FullName,
                    searchRequest.IsVip.HasValue ? searchRequest.IsVip.Value : null,
                    searchRequest.SalesConsultantId.HasValue ? null : searchRequest.SalesConsultantId
                    );

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Error searching Customer", ex);
            }
        }

        public async Task<PaginationResult<CustomersBaoTdq>> SearchWithPagingAsync(CustomerBaoTdqSearchRequest request)
        {
            try
            {
                var result = await _customerBaoTdqRepository.SearchAsyncPaging(request);

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Error searching Customer", ex);
            }
        }

        public async Task<int> UpdateAsync(CustomersBaoTdq customer)
        {
            customer.UpdatedAt = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            return await _customerBaoTdqRepository.UpdateAsync(customer);
        }
    }
}
