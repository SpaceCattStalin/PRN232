using ElectricVManagement.Repositories.BaoTDQ.Models;
using ElectricVManagement.Services.BaoTDQ.DTOs;
using ElectricVManagement.Services.BaoTDQ.Interface;
using ElectricVManagement.Services.BaoTDQ.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectricVManagement.GraphQLWebAPI.BaoTDQ.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ConsultantController : Controller
    {
        private readonly SalesConsultantService _appointmentService;

        public ConsultantController(SalesConsultantService appointmentService)
        {
            _appointmentService = appointmentService;
        }
        [HttpGet]
        [Authorize(Roles = "1, 2")]
        public async Task<IActionResult> GetAll()
        {
            var consultants = await _appointmentService.GetAllAsync();
            return Ok(ApiResponse<List<SalesConsultantBaoTdq>>.SuccessResponse(consultants));
        }
    }
}
