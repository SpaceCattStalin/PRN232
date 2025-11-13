namespace ElectricVManagement.Services.BaoTDQ.DTOs
{
    public class LoginDTO
    {
        public string? Username { get; set; } = default!;

        public string Password { get; set; } = default!;
        public string? PhoneNumber { get; set; } = default!;
        public string? EmployeeCode { get; set; } = default!;
        public bool? IsActive { get; set; } = false;
    }
}
