using ElectricVManagement.BusinessObject.Shared.Models.BaoTDQ;
using MassTransit;
using System.Text.Json;

namespace ElectricVManagement.SalesConsultantBaoTdq.Microservices.BaoTDQ.Consumer
{
    public class CustomerMicroserviceConsumer : IConsumer<CustomersBaoTdq>
    {
        private readonly ILogger _logger;
        public CustomerMicroserviceConsumer(ILogger<CustomerMicroserviceConsumer> logger)
        {
            _logger = logger;
        }
        public Task Consume(ConsumeContext<CustomersBaoTdq> context)
        {
            var message = context.Message;

            var messageJsonString = JsonSerializer.Serialize(message);

            var messageLog = string.Format("{0} *** RECEIVE ** data from customer queue on RabbitMQ", DateTime.Now, messageJsonString);

            _logger.LogInformation("{Timestamp} *** RECEIVE *** Data from customer queue on RabbitMQ: {CustomerJson}",
                 DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                 messageJsonString);

            return Task.CompletedTask;
        }
    }
}
