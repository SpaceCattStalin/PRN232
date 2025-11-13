using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;


namespace ElectricVManagement.SoapServices.BaoTDQ.Models;
[DataContract]

[Table("SalesConsultantsBaoTDQ")]
public class SalesConsultantBaoTdq
{
    [DataMember]
    [Key]
    [Column("SalesConsultantId")]
    public int SalesConsultantId { get; set; }
    [DataMember]

    [Required, StringLength(100)]
    public string FullName { get; set; }
    [DataMember]

    [StringLength(20)]
    public string PhoneNumber { get; set; }
    [DataMember]

    [StringLength(100)]
    public string Email { get; set; }
    [DataMember]

    [StringLength(100)]
    public string Department { get; set; }
    [DataMember]

    [Column(TypeName = "int")]
    public int? HireDate { get; set; }
    [DataMember]

    public bool IsActive { get; set; }
    [DataMember]
    // Quan hệ: 1 SalesConsultant có nhiều Customers
    [JsonIgnore]
    public virtual List<CustomersBaoTdq> Customers { get; set; }
}


