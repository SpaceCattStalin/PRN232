using ElectricVManagement.Repositories.BaoTDQ.Basic;
using ElectricVManagement.Repositories.BaoTDQ.DatabaseContext;
using ElectricVManagement.Repositories.BaoTDQ.Models;
using ElectricVManagement.Repositories.BaoTDQ.Models.ModelsExtensions;
using Microsoft.EntityFrameworkCore;

namespace ElectricVManagement.Repositories.BaoTDQ.Repositories
{
    public class CustomerBaoTDQRepository : GenericRepository<CustomersBaoTdq>
    {
        public CustomerBaoTDQRepository() : base()
        {

        }

        public CustomerBaoTDQRepository(FA25_PRN232_SE1717_G1_ElectricVehicleManagementContext context) : base(context)
        {

        }

        public async Task<List<CustomersBaoTdq>> GetAllCustomers()
        {
            var customers = await _context.CustomersBaoTdqs
                .Include(c => c.SalesConsultant)
                .ToListAsync();

            return customers;
        }


        public async Task<CustomersBaoTdq> GetCustomerWithConsultant(int id)
        {
            var customer = await _context.CustomersBaoTdqs.Include(c => c.SalesConsultant)
                .FirstOrDefaultAsync(c => c.CustomerBaoTdqid == id);

            return customer ?? throw new Exception("User with that id does not exist");
        }

        public async Task<List<CustomersBaoTdq>> SearchAsync(string? fullName, bool? isVip, int? saleConsultantId)
        {
            //var items = await _context.CustomersBaoTdqs
            //    .Include(c => c.SalesConsultant)
            //    .Where(c => (string.IsNullOrEmpty(fullName) || c.FullName.Contains(fullName))
            //    && (!isVip.HasValue || c.IsVip == isVip)
            //    && ((string.IsNullOrEmpty(saleDepartment) || c.SalesConsultant.Department.Contains(saleDepartment))))
            //    .ToListAsync();
            var query = _context.CustomersBaoTdqs.Include(c => c.SalesConsultant).AsQueryable();

            if (!string.IsNullOrEmpty(fullName))
                query = query.Where(c => c.FullName.Contains(fullName.Trim()));

            if (isVip.HasValue)
                query = query.Where(c => c.IsVip == isVip.Value);

            if (saleConsultantId.HasValue)
                query = query.Where(c => c.SalesConsultant.SalesConsultantId == saleConsultantId.Value);

            var items = await query
                .OrderByDescending(d => d.CreatedAt)
                .ToListAsync();

            return items;
        }

        public async Task<PaginationResult<CustomersBaoTdq>> SearchAsyncPaging(CustomerBaoTdqSearchRequest searchRequest)

        {
            var items = await this.SearchAsync(
                 String.IsNullOrEmpty(searchRequest.FullName) ? null : searchRequest.FullName,
                 searchRequest.IsVip.HasValue ? searchRequest.IsVip.Value : null,
                 searchRequest.SalesConsultantId.HasValue ? searchRequest.SalesConsultantId : null
                 );


            var totalItems = items.Count();


            var totalPages = (int)Math.Ceiling((double)totalItems / searchRequest.pageSize);

            PaginationResult<CustomersBaoTdq> paginatedItems = new PaginationResult<CustomersBaoTdq>
            {
                TotalItems = totalItems,
                CurrentPage = searchRequest.currentPage,
                TotalPages = totalPages,
                PageSize = searchRequest.pageSize,
                Items = items
                .Skip((searchRequest.currentPage - 1) * searchRequest.pageSize)
                .Take(searchRequest.pageSize)
                .ToList()
            };

            return paginatedItems;
        }
    }
}
