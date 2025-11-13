namespace ElectricVManagement.WebAPI.BaoTDQ.DTOs
{
    public class CustomerCreateDto
    {
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public int DateOfBirth { get; set; }
        public bool IsVip { get; set; }
        public int SalesConsultantId { get; set; }
    }

}
