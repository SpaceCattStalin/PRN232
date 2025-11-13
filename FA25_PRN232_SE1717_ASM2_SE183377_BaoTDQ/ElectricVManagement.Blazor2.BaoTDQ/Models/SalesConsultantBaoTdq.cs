using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ElectricVManagement.Blazor2.BaoTDQ.Models
{
    public class SalesConsultantBaoTdq
    {
        public int SalesConsultantId { get; set; }

        public string FullName { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public string Department { get; set; }

        public int? HireDate { get; set; }

        public bool IsActive { get; set; }

        public virtual List<CustomersBaoTdq>? Customers { get; set; }
    }
    public partial class GetAllSalesResponse
    {
        public List<SalesConsultantBaoTdq> sales { get; set; }
    }
}
