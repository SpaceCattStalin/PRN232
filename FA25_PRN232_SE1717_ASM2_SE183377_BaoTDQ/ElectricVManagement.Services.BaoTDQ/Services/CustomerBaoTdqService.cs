using ElectricVManagement.Repositories.BaoTDQ;
using ElectricVManagement.Repositories.BaoTDQ.Interfaces;
using ElectricVManagement.Repositories.BaoTDQ.Models;
using ElectricVManagement.Repositories.BaoTDQ.Models.ModelsExtensions;
using ElectricVManagement.Repositories.BaoTDQ.Repositories;
using ElectricVManagement.Services.BaoTDQ.Interface;

namespace ElectricVManagement.Services.BaoTDQ.Services
{
    public class CustomerBaoTdqService : ICustomerBaoTdqService
    {
        //private readonly CustomerBaoTDQRepository _customerBaoTdqRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly CustomerBaoTDQRepository _customerBaoTdqRepository;

        public CustomerBaoTdqService()
        {
            _unitOfWork = new UnitOfWork();
            //_customerBaoTdqRepository = new CustomerBaoTDQRepository();
        }

        public async Task<int> CreateAsync(CustomersBaoTdq customer)
        {
            int currentTimestamp = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            customer.CreatedAt = currentTimestamp;
            customer.UpdatedAt = currentTimestamp;
            return await _unitOfWork.customerRepository.CreateAsync(customer);
            //return await _customerBaoTdqRepository.CreateAsync(customer);
        }

        public async Task<bool> DeleteAsync(CustomersBaoTdq customer)
        {
            return await _unitOfWork.customerRepository.RemoveAsync(customer);
        }

        public async Task<bool> DeleteAsync(int customerId)
        {
            var entity = await _unitOfWork.customerRepository.GetByIdAsync(customerId);

            return await _unitOfWork.customerRepository.RemoveAsync(entity);
        }

        public async Task<List<CustomersBaoTdq>> GetAllAsync()
        {
            return await _unitOfWork.customerRepository.GetAllAsync();
            //return await _customerBaoTdqRepository.GetAllCustomers();
        }

        public async Task<CustomersBaoTdq> GetByIdAsync(int id)
        {
            return await _unitOfWork.customerRepository.GetCustomerWithConsultant(id);
            //return await _customerBaoTdqRepository.GetCustomerWithConsultant(id);
        }

        public async Task<List<CustomersBaoTdq>> SearchWithNoPagingAsync(CustomerBaoTdqSearchRequest searchRequest)
        {
            try
            {
                //var result = await _customerBaoTdqRepository.SearchAsync(
                var result = await _unitOfWork.customerRepository.SearchAsync(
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
                //var result = await _customerBaoTdqRepository.SearchAsyncPaging(request);
                var result = await _unitOfWork.customerRepository.SearchAsyncPaging(request);

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Error searching Customer", ex);
            }
        }

        public async Task<int> UpdateAsync(CustomersBaoTdq customer)
        {
            //customer.UpdatedAt = DateTime.UtcNow;
            customer.UpdatedAt = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            //return await _customerBaoTdqRepository.UpdateAsync(customer);
            return await _unitOfWork.customerRepository.UpdateAsync(customer);
        }
    }
}
