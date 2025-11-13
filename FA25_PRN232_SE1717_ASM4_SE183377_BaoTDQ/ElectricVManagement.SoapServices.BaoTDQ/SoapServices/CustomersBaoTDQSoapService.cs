using ElectricVManagement.Services.BaoTDQ.Interfaces;
using ElectricVManagement.SoapServices.BaoTDQ.Models;
using System.ServiceModel;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ElectricVManagement.SoapServices.BaoTDQ.SoapServices
{
    [ServiceContract]
    public interface ICustomersBaoTDQSoapService
    {
        [OperationContract]
        List<CustomersBaoTdq> GetAll();

        [OperationContract]
        CustomersBaoTdq GetById(int id);

        [OperationContract]
        int Create(CustomersBaoTdq customer);

        [OperationContract]
        int Update(CustomersBaoTdq customer);

        [OperationContract]
        int Delete(int id);
    }
    public class CustomersBaoTDQSoapService : ICustomersBaoTDQSoapService
    {
        private readonly IServiceProviders _serviceProviders;

        public CustomersBaoTDQSoapService(IServiceProviders serviceProviders)
        {
            _serviceProviders = serviceProviders;
        }

        public int Create(CustomersBaoTdq customer)
        {
            // Map SOAP model → EF Domain model
            var customerModel = new ElectricVManagement.Repositories.BaoTDQ.Models.CustomersBaoTdq
            {
                FullName = customer.FullName,
                PhoneNumber = customer.PhoneNumber,
                Email = customer.Email,
                Address = customer.Address,
                DateOfBirth = customer.DateOfBirth,
                IsVip = customer.IsVip,
                SalesConsultantId = customer.SalesConsultantId,
            };

            return _serviceProviders.CustomerBaoTDQService
                .CreateAsync(customerModel)
                .GetAwaiter().GetResult();
        }

        public int Update(CustomersBaoTdq customer)
        {
            var customerModel = new ElectricVManagement.Repositories.BaoTDQ.Models.CustomersBaoTdq
            {
                CustomerBaoTdqid = customer.CustomerBaoTdqid,
                FullName = customer.FullName,
                PhoneNumber = customer.PhoneNumber,
                Email = customer.Email,
                Address = customer.Address,
                DateOfBirth = customer.DateOfBirth,
                IsVip = customer.IsVip,
                SalesConsultantId = customer.SalesConsultantId,
                TotalSpent = customer.TotalSpent,
                CreatedAt = customer.CreatedAt,
                UpdatedAt = customer.UpdatedAt
            };

            return _serviceProviders.CustomerBaoTDQService
                .UpdateAsync(customerModel)
                .GetAwaiter().GetResult();
        }


        public int Delete(int id)
        {
            var deleted = _serviceProviders.CustomerBaoTDQService
                .DeleteAsync(id)
                .GetAwaiter().GetResult();

            return deleted ? 1 : 0;
        }

        //public List<CustomersBaoTdq> GetAll()
        //{
        //    var customerList = _serviceProviders.CustomerBaoTDQService
        //        .GetAllAsync()
        //        .GetAwaiter().GetResult();

        //    // Fix circular reference for SOAP:
        //    var opt = new JsonSerializerOptions
        //    {
        //        ReferenceHandler = ReferenceHandler.IgnoreCycles,
        //        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        //    };

        //    var json = JsonSerializer.Serialize(customerList, opt);
        //    return JsonSerializer.Deserialize<List<CustomersBaoTdq>>(json);
        //}
        public List<CustomersBaoTdq> GetAll()
        {
            var customers = _serviceProviders.CustomerBaoTDQService
                .GetAllAsync()
                .GetAwaiter().GetResult();

            // Map domain → SOAP DTO
            var soapList = customers.Select(c => new CustomersBaoTdq
            {
                CustomerBaoTdqid = c.CustomerBaoTdqid,
                FullName = c.FullName,
                PhoneNumber = c.PhoneNumber,
                Email = c.Email,
                Address = c.Address,
                DateOfBirth = c.DateOfBirth,
                IsVip = c.IsVip,
                TotalSpent = c.TotalSpent,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt,
                SalesConsultantId = c.SalesConsultantId,

                // ✅ Add this
                SalesConsultantName = c.SalesConsultant != null
                                        ? c.SalesConsultant.FullName
                                        : null
            }).ToList();

            return soapList;
        }


        //public CustomersBaoTdq GetById(int id)
        //{
        //    var customer = _serviceProviders.CustomerBaoTDQService
        //        .GetByIdAsync(id)
        //        .GetAwaiter().GetResult();

        //    var customerModel = new ElectricVManagement.SoapServices.BaoTDQ.Models.CustomersBaoTdq
        //    {
        //        CustomerBaoTdqid = customer.CustomerBaoTdqid,
        //        FullName = customer.FullName,
        //        PhoneNumber = customer.PhoneNumber,
        //        Email = customer.Email,
        //        Address = customer.Address,
        //        DateOfBirth = customer.DateOfBirth,
        //        IsVip = customer.IsVip,
        //        SalesConsultantId = customer.SalesConsultantId,
        //        TotalSpent = customer.TotalSpent,
        //        CreatedAt = customer.CreatedAt,
        //        UpdatedAt = customer.UpdatedAt
        //    };
        //    return customerModel;
        //}
        public CustomersBaoTdq GetById(int id)
        {
            var customer = _serviceProviders.CustomerBaoTDQService
                .GetByIdAsync(id)
                .GetAwaiter().GetResult();

            if (customer == null) return null;

            return new CustomersBaoTdq
            {
                CustomerBaoTdqid = customer.CustomerBaoTdqid,
                FullName = customer.FullName,
                PhoneNumber = customer.PhoneNumber,
                Email = customer.Email,
                Address = customer.Address,
                DateOfBirth = customer.DateOfBirth,
                IsVip = customer.IsVip,
                TotalSpent = customer.TotalSpent,
                CreatedAt = customer.CreatedAt,
                UpdatedAt = customer.UpdatedAt,
                SalesConsultantId = customer.SalesConsultantId,

                // ✅ Add this
                SalesConsultantName = customer.SalesConsultant != null
                                        ? customer.SalesConsultant.FullName
                                        : null
            };
        }

    }
}
