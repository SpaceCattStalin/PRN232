using ElectricVManagement.Blazor2.BaoTDQ.Models;
using ElectricVManagement.Repositories.BaoTDQ.Models.ModelsExtensions;
using GraphQL;
using GraphQL.Client.Abstractions;
using System.Text.Json;
using System.Transactions;

namespace ElectricVManagement.Blazor2.BaoTDQ.GraphQLClients
{
    public class GraphQLConsumer
    {
        private readonly IGraphQLClient _client;

        public GraphQLConsumer(IGraphQLClient client)
        {
            _client = client;
        }

        public async Task<List<CustomersBaoTdq>> GetAll()
        {
            var query = @"query AllCustomer {
                    allCustomer {
                        customerBaoTdqid
                        fullName
                        phoneNumber
                        email
                        address
                        dateOfBirth
                        isVip
                        totalSpent
                        createdAt
                        updatedAt
                        salesConsultantId
                  }
            }";

            var response = await _client.SendQueryAsync<CustomersBaoTdqGraphQLResponse>(query);

            var result = response?.Data?.allCustomer?.ToList();

            return result;
        }
        public async Task<CustomersBaoTdq> GetCustomer(int cusId)
        {
            var query = @"query Customer ($customerId: Int!) {
                    customer(id: $customerId) {
                        customerBaoTdqid
                        fullName
                        phoneNumber
                        email
                        address
                        dateOfBirth
                        isVip
                        totalSpent
                        createdAt
                        updatedAt
                        salesConsultantId
                        salesConsultant {
                            salesConsultantId
                            fullName
                            phoneNumber
                            email
                            department
                            hireDate
                            isActive
                        }
                  }
            }";

            var request = new GraphQLRequest()
            {
                Query = query,
                Variables = new { customerId = cusId }
            };

            var response = await _client.SendQueryAsync<GetCustomerBaoTdqGraphQLResponse>(request);

            var result = response?.Data?.customer;

            return result;
        }

        public async Task<int> Create(CustomersBaoTdq customer)
        {

            var query = @"mutation CreateCustomerBaoTdq ($input: CustomersBaoTdqInput!) {
                createCustomerBaoTdq(customer: $input)
            }";
            var request = new GraphQLRequest()
            {
                Query = query,
                Variables = new { input = customer }
            };

            var response = await _client.SendMutationAsync<CreateCustomerBaoTdqGraphQLResponse>(request);
            var result = response.Data.createCustomerBaoTdq;

            return result;
        }

        public async Task<PaginationResult<CustomersBaoTdq>> GetAllWithPaging(CustomerBaoTdqSearchRequest searchRequest)
        {
            var query = @"
            query SearchWithPaging ($request: CustomerBaoTdqSearchRequestInput!) {
                searchWithPaging(request: $request) {
                    totalItems
                    totalPages
                    currentPage
                    pageSize
                    items {
                        customerBaoTdqid
                        fullName
                        phoneNumber
                        email
                        address
                        dateOfBirth
                        isVip
                        totalSpent
                        createdAt
                        updatedAt
                        salesConsultantId
                        salesConsultant {
                            fullName
                        }
                    }
                }
            }";

            var request = new GraphQLRequest()
            {
                Query = query,
                Variables = new { request = searchRequest }
            };

            var res = await _client.SendQueryAsync<GetCustomersWithPaging>(request);
            var result = res.Data.searchWithPaging;

            return result;
        }

        public async Task<List<SalesConsultantBaoTdq>> GetAllSales()
        {
            var query = @"query Sales {
                 sales {
                    salesConsultantId
                    fullName
                    phoneNumber
                    email
                    department
                    hireDate
                    isActive
                }
            }";
            var response = await _client.SendQueryAsync<SalesBaoTdqGraphQLResponse>(query);
            var result = response?.Data?.sales.ToList();

            return result;
        }

        public async Task<int> UpdateCustomer(CustomersBaoTdq customer)
        {
            var mutation = @"mutation UpdateCustomerBaoTdq ($input: CustomersBaoTdqInput!) {
                updateCustomerBaoTdq(customer: $input)    
            }";

            var request = new GraphQLRequest()
            {
                Query = mutation,
                Variables = new
                {
                    input = customer
                }
            };

            var response = await _client.SendMutationAsync<UpdateCustomerBaoTdqGraphQLResponse>(request);
            var result = response.Data.updateCustomerBaoTdq;

            return result;
        }

        //public async Task<bool> DeleteCustomer(CustomersBaoTdq customer)
        //{
        //    var mutation = @"mutation DeleteCustomerBaoTdq ($input: CustomersBaoTdqInput!) {
        //        deleteCustomerBaoTdq(customer: $input)    
        //    }";
        //    var customerJson = JsonSerializer.Serialize(customer, new JsonSerializerOptions { WriteIndented = true });
        //    Console.WriteLine("Customer being sent to GraphQL:\n" + customerJson);

        //    var request = new GraphQLRequest()
        //    {
        //        Query = mutation,
        //        Variables = new
        //        {
        //            input = new
        //            {
        //                customerBaoTdqid = customer.CustomerBaoTdqid,
        //                isVip = customer.IsVip,
        //                totalSpent = customer.TotalSpent,
        //                salesConsultantId = customer.SalesConsultantId,
        //            }
        //        }
        //    };

        //    var response = await _client.SendMutationAsync<DeleteCustomerBaoTdqGraphQLResponse>(request);
        //    var result = response.Data.deleteCustomerBaoTdq;

        //    return result;
        //}
        public async Task<bool> DeleteCustomer(int customerId)
        {
            // Only send the ID in the input
            var mutation = @"
                mutation DeleteCustomerBaoTdq($customerId: Int!) {
                    deleteCustomerBaoTdq(customerId: $customerId)
                }";

            var request = new GraphQLRequest
            {
                Query = mutation,
                Variables = new { customerId }
            };

            var response = await _client.SendMutationAsync<DeleteCustomerBaoTdqGraphQLResponse>(request);

            // Make sure to check for null data to avoid exceptions
            return response?.Data?.deleteCustomerBaoTdq ?? false;
        }

    }
}
