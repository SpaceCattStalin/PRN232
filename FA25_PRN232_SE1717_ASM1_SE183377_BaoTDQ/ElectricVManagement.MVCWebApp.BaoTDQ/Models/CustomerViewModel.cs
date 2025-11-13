using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectricVManagement.MVCWebApp.BaoTDQ.Models
{
    public class CustomerVm
    {
        public int CustomerBaoTdqid { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public int? DateOfBirth { get; set; }
        public DateTime? DateOfBirthDisplay { get; set; }
        public bool IsVip { get; set; }
        public decimal TotalSpent { get; set; }
        public int SalesConsultantId { get; set; }
        public string SalesConsultantName { get; set; }

    }

    public class CustomerCreateVm
    {
        [Required(ErrorMessage = "Full name không được để trống")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Số điện thoại không được để trống")]
        [RegularExpression(@"^\+?\d{7,20}", ErrorMessage = "Số điện thoại không đúng định dạng")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Email không được để trống")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Địa chỉ không được để trống")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Ngày sinh không được để trống")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        public bool IsVip { get; set; }

        public int SalesConsultantId { get; set; }
    }
    public class CustomerUpdateVm
    {
        public int CustomerBaoTdqid { get; set; }

        [Required(ErrorMessage = "Full name không được để trống")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Số điện thoại không được để trống")]
        [RegularExpression(@"^\+?\d{7,20}", ErrorMessage = "Số điện thoại không đúng định dạng")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Email không được để trống")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Địa chỉ không được để trống")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Ngày sinh không được để trống")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Column(TypeName = "decimal(15, 2)")]
        [DisplayFormat(DataFormatString = "{0:N0}", ApplyFormatInEditMode = false)]
        public decimal TotalSpent { get; set; }
        public bool IsVip { get; set; }
        [Column(TypeName = "int")]
        public int? CreatedAt { get; set; }

        [Column(TypeName = "int")]
        public int? UpdatedAt { get; set; }
        public int SalesConsultantId { get; set; }
    }
}
