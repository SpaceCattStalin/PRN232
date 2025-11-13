using ElectricVManagement.Repositories.BaoTDQ.Models;
using ElectricVManagement.Repositories.BaoTDQ.Models.ModelsExtensions;
using ElectricVManagement.Services.BaoTDQ.DTOs;
using ElectricVManagement.Services.BaoTDQ.Interface;
using ElectricVManagement.Services.BaoTDQ.Services;
using ElectricVManagement.WebAPI.BaoTDQ.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace ElectricVManagement.WebAPI.BaoTDQ.Controllers
{
    //Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : Controller
    {
        private readonly ICustomerBaoTdqService _customerBaoTdqService;

        public CustomerController(ICustomerBaoTdqService customerBaoTdqService)
        {
            _customerBaoTdqService = customerBaoTdqService;
        }

        //[EnableQuery]
        [HttpGet]
        [Authorize(Roles = "1, 2")]
        public async Task<IActionResult> GetAll()
        {
            var customers = await _customerBaoTdqService.GetAllAsync();
            return Ok(ApiResponse<List<CustomersBaoTdq>>.SuccessResponse(customers));
            //return Ok(customers.AsQueryable());
        }


        [Authorize(Roles = "1, 2")]
        [HttpGet("search")]
        public async Task<IActionResult> SearchNoPaging(
            [FromQuery] string? fullname,
            [FromQuery] int? salesConsultant,
            [FromQuery] bool? isVip = null
            )
        {
            var result = await _customerBaoTdqService.SearchWithNoPagingAsync(
                new CustomerBaoTdqSearchRequest
                {
                    FullName = fullname,
                    IsVip = isVip,
                    SalesConsultantId = salesConsultant,
                });

            return Ok(ApiResponse<List<CustomersBaoTdq>>.SuccessResponse(result));
        }

        [Authorize(Roles = "1, 2, 3")]
        [HttpGet("search-paging")]
        public async Task<IActionResult> SearchPaging(
           [FromQuery] string? fullname,
           [FromQuery] int? salesConsultant,
           [FromQuery] int pageSize = 3,
           [FromQuery] int currentPage = 1,
           [FromQuery] bool? isVip = null
           )
        {
            var result = await _customerBaoTdqService.SearchWithPagingAsync(
                new CustomerBaoTdqSearchRequest
                {
                    FullName = fullname,
                    IsVip = isVip,
                    SalesConsultantId = salesConsultant,
                    currentPage = currentPage,
                    pageSize = pageSize
                });

            return Ok(ApiResponse<PaginationResult<CustomersBaoTdq>>.SuccessResponse(result));
        }

        [Authorize(Roles = "1, 3")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(string id)
        {
            if (!int.TryParse(id, out int customerId))
            {
                return BadRequest("Invalid customer ID format");
            }

            try
            {
                var result = await _customerBaoTdqService.GetByIdAsync(customerId);

                return Ok(ApiResponse<CustomersBaoTdq>.SuccessResponse(result));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        //[Authorize(Roles = "1, 3")]
        //[HttpPost]
        //public async Task<IActionResult> Create([FromBody] CustomersBaoTdq customer)
        //{
        //    var res = await _customerBaoTdqService.CreateAsync(customer);
        //    if (res == 0)
        //    {
        //        return BadRequest(ApiResponse<int>.BadRequestResponse("Create failed"));
        //    }

        //    return Ok(ApiResponse<int>.SuccessResponse(res, "Create successful"));
        //}
        [Authorize(Roles = "1, 3")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CustomerCreateDto dto)
        {
            var entity = new CustomersBaoTdq
            {
                FullName = dto.FullName,
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email,
                Address = dto.Address,
                DateOfBirth = dto.DateOfBirth,
                IsVip = dto.IsVip,
                SalesConsultantId = dto.SalesConsultantId,
                CreatedAt = int.Parse(DateTime.Now.ToString("yyyyMMdd"))
            };

            var res = await _customerBaoTdqService.CreateAsync(entity);

            if (res == 0)
                return BadRequest(ApiResponse<int>.BadRequestResponse("Create failed"));

            return Ok(ApiResponse<int>.SuccessResponse(res, "Create successful"));
        }
        [Authorize(Roles = "1")]
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] CustomerUpdateDto dto)
        {
            var entity = new CustomersBaoTdq
            {
                CustomerBaoTdqid = dto.CustomerBaoTdqid,
                UpdatedAt = dto.UpdatedAt,
                FullName = dto.FullName,
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email,
                Address = dto.Address,
                DateOfBirth = dto.DateOfBirth,
                IsVip = dto.IsVip,
                SalesConsultantId = dto.SalesConsultantId,
                TotalSpent = dto.TotalSpent,
                CreatedAt = dto.CreatedAt
            };
            var res = await _customerBaoTdqService.UpdateAsync(entity);
            if (res == 0)
            {
                return BadRequest(ApiResponse<int>.BadRequestResponse("Update failed"));
            }

            return Ok(ApiResponse<int>.SuccessResponse(res, "Update successful"));
        }

        //[Authorize(Roles = "1")]
        //[HttpPut]
        //public async Task<IActionResult> Put(CustomersBaoTdq customer)
        //{
        //    var res = await _customerBaoTdqService.UpdateAsync(customer);
        //    if (res == 0)
        //    {
        //        return BadRequest(ApiResponse<int>.BadRequestResponse("Update failed"));
        //    }

        //    return Ok(ApiResponse<int>.SuccessResponse(res, "Update successful"));
        //}

        [HttpDelete("{id}")]

        [Authorize(Roles = "1")]
        //public async Task<IActionResult> Delete(CustomersBaoTdq customer)
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _customerBaoTdqService.DeleteAsync(id);
            if (result)
            {
                return Ok(ApiResponse<bool>.SuccessResponse(result, "Delete successful"));
            }

            return BadRequest(ApiResponse<bool>.BadRequestResponse("Delete failed"));
        }
        //{{baseUrl}}/api/customer/odata-customers?$filter=contains(address,'HCMC')
        //{{baseUrl}}/api/customer/odata-customers?$filter = fullname eq 'Hoang Mai'
        //{{baseUrl}}/api/customer/odata-customers?select = email, address
        [EnableQuery]
        [HttpGet("odata-customers")]
        public async Task<IActionResult> GetAllOData()
        {
            var customers = await _customerBaoTdqService.GetAllAsync();
            return Ok(customers.AsQueryable()); // raw
        }

    }
}
