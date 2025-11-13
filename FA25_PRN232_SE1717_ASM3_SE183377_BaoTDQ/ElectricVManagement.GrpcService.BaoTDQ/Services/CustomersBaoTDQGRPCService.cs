using Azure.Core;
using ElectricVManagement.GrpcService.BaoTDQ.Protos;
using ElectricVManagement.Repositories.BaoTDQ.Models;
using ElectricVManagement.Repositories.BaoTDQ.Models.ModelsExtensions;
using ElectricVManagement.Services.BaoTDQ.Interfaces;
using Grpc.Core;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ElectricVManagement.Services.BaoTDQ.Services
{
    public class CustomersBaoTdqGRPCService : CustomersBaoTdqGRPC.CustomersBaoTdqGRPCBase
    {
        private readonly IServiceProviders _serviceProviders;

        public CustomersBaoTdqGRPCService(IServiceProviders serviceProviders)
        {
            _serviceProviders = serviceProviders;
        }

        public override async Task<CustomersBaoTdqList> GetAllAsync(EmptyRequest request,
            ServerCallContext context)
        {
            var result = new CustomersBaoTdqList();
            try
            {
                var customerList = await _serviceProviders.CustomerBaoTDQService.GetAllAsync();

                var opt = new JsonSerializerOptions()
                {
                    ReferenceHandler = ReferenceHandler.IgnoreCycles,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                var customerListJsonString = JsonSerializer.Serialize(customerList, opt);

                var items = JsonSerializer.Deserialize<List<CustomersBaoTdqGrpc>>(customerListJsonString);

                result.Items.AddRange(items);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return result;
        }

        public override async Task<SalesConsultantBaoTdqList> GetAllSales(EmptyRequest request, ServerCallContext context)
        {
            var result = new SalesConsultantBaoTdqList();
            try
            {
                var salesList = await _serviceProviders.SalesConsultantBaoTdqService.GetAllAsync();
                var opt = new JsonSerializerOptions()
                {
                    ReferenceHandler = ReferenceHandler.IgnoreCycles,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                var customerListJsonString = JsonSerializer.Serialize(salesList, opt);

                var items = JsonSerializer.Deserialize<List<SalesConsultantBaoTdqGrpc>>(customerListJsonString);

                result.Items.AddRange(items);

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return result;
        }

        public override async Task<CustomersBaoTdqGrpc> GetByIdAsync(CustomerBaoTdqGrpcIdRequest request, ServerCallContext context)
        {
            try
            {
                if (request.Id <= 0)
                {
                    throw new RpcException(new Status(StatusCode.InvalidArgument, "Customer with that id is not founded."));
                }

                var customer = await _serviceProviders.CustomerBaoTDQService.GetByIdAsync(request.Id);

                var grpcCustomer = new CustomersBaoTdqGrpc
                {
                    CustomerBaoTdqid = customer.CustomerBaoTdqid,
                    Address = customer.Address,
                    DateOfBirth = customer.DateOfBirth.Value,
                    Email = customer.Email,
                    FullName = customer.FullName,
                    IsVip = customer.IsVip,
                    PhoneNumber = customer.PhoneNumber,
                    SalesConsultantId = customer.SalesConsultantId,
                    CreatedAt = customer.CreatedAt.Value,
                    UpdatedAt = customer.UpdatedAt.Value,
                    TotalSpent = (double)customer.TotalSpent,
                };

                var grpcConsultant = new SalesConsultantBaoTdqGrpc
                {
                    SalesConsultantId = customer.SalesConsultant.SalesConsultantId,
                    FullName = customer.SalesConsultant.FullName,
                };

                grpcCustomer.SalesConsultant = grpcConsultant;

                return grpcCustomer;

            }
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, ex.Message));
            }
        }

        public override async Task<MutationRelay> CreateAsync(CustomersBaoTdqGrpcCreateRequest request, ServerCallContext context)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.FullName))
                    throw new RpcException(new Status(StatusCode.InvalidArgument, "FullName is required."));

                if (string.IsNullOrWhiteSpace(request.PhoneNumber) || request.PhoneNumber.Length < 8)
                    throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid phone number."));

                if (string.IsNullOrWhiteSpace(request.Email) || !request.Email.Contains("@"))
                    throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid email address."));

                if (request.DateOfBirth <= 0)
                    throw new RpcException(new Status(StatusCode.InvalidArgument, "DateOfBirth must be provided."));

                var dob = DateTimeOffset.FromUnixTimeSeconds(request.DateOfBirth).Date;
                if (dob > DateTime.UtcNow.Date)
                    throw new RpcException(new Status(StatusCode.InvalidArgument, "DateOfBirth cannot be in the future."));
                if (dob < DateTime.UtcNow.AddYears(-120).Date)
                    throw new RpcException(new Status(StatusCode.InvalidArgument, "DateOfBirth is not realistic."));

                if (request.SalesConsultantId <= 0)
                    throw new RpcException(new Status(StatusCode.InvalidArgument, "SalesConsultantId must be greater than zero."));

                var customerModel = new CustomersBaoTdq
                {
                    FullName = request.FullName,
                    DateOfBirth = request.DateOfBirth,
                    Email = request.Email,
                    IsVip = request.IsVip,
                    PhoneNumber = request.PhoneNumber,
                    SalesConsultantId = request.SalesConsultantId,
                    Address = request.Address,
                };

                var result = await _serviceProviders.CustomerBaoTDQService.CreateAsync(customerModel);

                if (result == 0)
                {
                    return new MutationRelay
                    {
                        Result = 0,
                        Message = "Create customer failed!"
                    };
                }

                return new MutationRelay
                {
                    Result = 1,
                    Message = "Create customer successfully!"
                };
            }
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, ex.Message));
            }
        }

        public override async Task<MutationRelay> UpdateAsync(CustomersBaoTdqGrpcUpdateRequest request, ServerCallContext context)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.FullName))
                    throw new RpcException(new Status(StatusCode.InvalidArgument, "FullName is required."));

                if (string.IsNullOrWhiteSpace(request.PhoneNumber) || request.PhoneNumber.Length < 8)
                    throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid phone number."));

                if (string.IsNullOrWhiteSpace(request.Email) || !request.Email.Contains("@"))
                    throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid email address."));

                if (request.DateOfBirth <= 0)
                    throw new RpcException(new Status(StatusCode.InvalidArgument, "DateOfBirth must be provided."));

                var dob = DateTimeOffset.FromUnixTimeSeconds(request.DateOfBirth).Date;
                if (dob > DateTime.UtcNow.Date)
                    throw new RpcException(new Status(StatusCode.InvalidArgument, "DateOfBirth cannot be in the future."));
                if (dob < DateTime.UtcNow.AddYears(-120).Date)
                    throw new RpcException(new Status(StatusCode.InvalidArgument, "DateOfBirth is not realistic."));

                if (request.SalesConsultantId <= 0)
                    throw new RpcException(new Status(StatusCode.InvalidArgument, "SalesConsultantId must be greater than zero."));

                var existingCustomer = await _serviceProviders.CustomerBaoTDQService.GetByIdAsync(request.CustomerBaoTDQid);

                if (existingCustomer == null)
                {
                    return new MutationRelay
                    {
                        Result = 0,
                        Message = $"Customer with id {request.CustomerBaoTDQid} not found!"
                    };
                }

                existingCustomer.FullName = request.FullName;
                existingCustomer.DateOfBirth = request.DateOfBirth;
                existingCustomer.Email = request.Email;
                existingCustomer.IsVip = request.IsVip;
                existingCustomer.Address = request.Address;
                existingCustomer.PhoneNumber = request.PhoneNumber;
                existingCustomer.SalesConsultantId = request.SalesConsultantId;
                existingCustomer.TotalSpent = (decimal)request.TotalSpent;

                var result = await _serviceProviders.CustomerBaoTDQService.UpdateAsync(existingCustomer);

                if (result == 0)
                {
                    return new MutationRelay
                    {
                        Result = 0,
                        Message = "Update customer failed!"
                    };
                }

                return new MutationRelay
                {
                    Result = 1,
                    Message = "Update customer successfully!"
                };

            }
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, ex.Message));
            }
        }

        public override async Task<SearchResult> SearchWithPaging(GetAllWithSearchAndPaging request, ServerCallContext context)
        {
            try
            {
                var searchRequest = new CustomerBaoTdqSearchRequest
                {
                    currentPage = request.CurrentPage,
                    pageSize = request.PageSize,
                    FullName = request.FullName,
                    IsVip = request.IsVip,
                    SalesConsultantId = request.SalesConsultantId
                };

                var result = await _serviceProviders.CustomerBaoTDQService.SearchWithPagingAsync(searchRequest);

                var response = new SearchResult
                {
                    CurrentPage = result.CurrentPage,
                    PageSize = result.PageSize,
                    TotalItems = result.TotalItems,
                    TotalPages = result.TotalPages,
                };

                response.Items.AddRange(result.Items.Select(item => new CustomersBaoTdqGrpc
                {
                    CustomerBaoTdqid = item.CustomerBaoTdqid,
                    Email = item.Email,
                    FullName = item.FullName,
                    IsVip = item.IsVip,
                    PhoneNumber = item.PhoneNumber,
                    SalesConsultantId = item.SalesConsultantId,
                    TotalSpent = (double)item.TotalSpent,
                    //CreatedAt = (int)item.CreatedAt.Value,
                    //UpdatedAt = (int)item.UpdatedAt.Value,
                    //DateOfBirth = item.DateOfBirth.Value,
                    DateOfBirth = item.DateOfBirth ?? 0,
                    CreatedAt = item.CreatedAt ?? 0,
                    UpdatedAt = item.UpdatedAt ?? 0,

                    Address = item.Address,

                    SalesConsultant = new SalesConsultantBaoTdqGrpc
                    {
                        SalesConsultantId = item.SalesConsultant.SalesConsultantId,
                        FullName = item.SalesConsultant.FullName
                    }
                }).ToList());


                return response;
            }
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, ex.Message));
            }
        }

        public override async Task<MutationRelay> DeleteAsync(CustomerBaoTdqGrpcIdRequest request, ServerCallContext context)
        {
            try
            {
                if (request.Id <= 0)
                {
                    throw new RpcException(new Status(StatusCode.InvalidArgument, "Customer with that id is not founded."));
                }

                var result = await _serviceProviders.CustomerBaoTDQService.DeleteAsync(request.Id);

                if (!result)
                {
                    return new MutationRelay
                    {
                        Result = 0,
                        Message = "Delete customer failed!"
                    };
                }


                return new MutationRelay
                {
                    Result = 1,
                    Message = "Delete customer successfully!"
                };
            }
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, ex.Message));
            }
        }
    }
}
