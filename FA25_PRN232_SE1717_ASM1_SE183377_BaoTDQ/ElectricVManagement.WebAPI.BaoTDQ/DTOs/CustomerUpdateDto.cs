using System.ComponentModel.DataAnnotations.Schema;

namespace ElectricVManagement.WebAPI.BaoTDQ.DTOs
{
    public class CustomerUpdateDto
    {
        public int CustomerBaoTdqid { get; set; }

        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public int DateOfBirth { get; set; }
        public bool IsVip { get; set; }
        public int SalesConsultantId { get; set; }
        public decimal TotalSpent { get; set; }
        public int? CreatedAt { get; set; }

        public int? UpdatedAt { get; set; }
    }

}
