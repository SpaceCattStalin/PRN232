using System.ComponentModel.DataAnnotations;

namespace ElectricVManagement.WebApp.BaoTDQ.ViewModels
{
    public class CustomerViewModel
    {
        public int CustomerBaoTdqid { get; set; }
        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Full Name must be at least 2 characters")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Phone Number is required")]
        [RegularExpression(@"^\d{9,11}$", ErrorMessage = "Phone number must be 9-11 digits")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email format")]
        public string Email { get; set; }
        public string Address { get; set; }
        [Required(ErrorMessage = "Date of Birth is required")]
        [CustomValidation(typeof(CustomerViewModel), nameof(ValidateDOB))]

        public int? DateOfBirth { get; set; }

        public bool IsVip { get; set; }

        public double TotalSpent { get; set; }

        public int CreatedAt { get; set; }
        public int UpdatedAt { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Please choose a Sales Consultant")]
        public int SalesConsultantId { get; set; }
        public string SalesConsultantName { get; set; }

        public static ValidationResult ValidateDOB(int? dobValue, ValidationContext context)
        {
            if (!dobValue.HasValue || dobValue.Value <= 0)
                return new ValidationResult("Date of Birth is required");

            var dob = DateTimeOffset.FromUnixTimeSeconds(dobValue.Value).Date;
            var today = DateTime.UtcNow.Date;

            if (dob > today)
                return new ValidationResult("Date of Birth cannot be in the future");

            int age = today.Year - dob.Year;
            if (dob > today.AddYears(-age)) age--;

            if (age is < 1 or > 120)
                return new ValidationResult("Age must be between 1 and 120");

            return ValidationResult.Success;
        }
    }
}
