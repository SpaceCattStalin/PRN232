using ElectricVManagement.Repositories.BaoTDQ.Models;
using ElectricVManagement.Repositories.BaoTDQ.Models.ModelsExtensions;

namespace ElectricVManagement.Services.BaoTDQ.Interface
{
    public interface ICustomerBaoTdqService
    {
        Task<List<CustomersBaoTdq>> GetAllAsync();
        Task<CustomersBaoTdq> GetByIdAsync(int id);
        Task<int> CreateAsync(CustomersBaoTdq customer);
        Task<int> UpdateAsync(CustomersBaoTdq customer);
        //Task<bool> DeleteAsync(CustomersBaoTdq customer);
        Task<bool> DeleteAsync(int customerId);

        Task<List<CustomersBaoTdq>> SearchWithNoPagingAsync(CustomerBaoTdqSearchRequest request);

        Task<PaginationResult<CustomersBaoTdq>> SearchWithPagingAsync(CustomerBaoTdqSearchRequest request);
    }
}
