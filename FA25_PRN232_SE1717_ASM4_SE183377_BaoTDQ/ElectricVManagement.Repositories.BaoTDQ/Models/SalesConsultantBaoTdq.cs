using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ElectricVManagement.Repositories.BaoTDQ.Models
{
    [Table("SalesConsultantsBaoTDQ")]
    public class SalesConsultantBaoTdq
    {
        [Key]
        [Column("SalesConsultantId")]
        public int SalesConsultantId { get; set; }

        [Required, StringLength(100)]
        public string FullName { get; set; }

        [StringLength(20)]
        public string PhoneNumber { get; set; }

        [StringLength(100)]
        public string Email { get; set; }

        [StringLength(100)]
        public string Department { get; set; }

        [Column(TypeName = "int")]
        public int? HireDate { get; set; }

        public bool IsActive { get; set; }

        // Quan hệ: 1 SalesConsultant có nhiều Customers
        [JsonIgnore]
        public virtual List<CustomersBaoTdq> Customers { get; set; }
    }

}
