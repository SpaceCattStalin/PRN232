using ElectricVManagement.BusinessObject.Shared.Models.BaoTDQ;
using MassTransit;
using MassTransit.Initializers;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Threading.Tasks;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ElectricVManagement.CustomerBaoTdq.Microservices.BaoTDQ.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly IBus _bus;
        public CustomerController(ILogger<CustomerController> logger, IBus bus)
        {
            _logger = logger;
            _bus = bus;
        }
        // GET: api/<Customer>
        //[HttpGet("get-all")]
        [HttpGet]
        public IEnumerable<CustomersBaoTdq> Get()
        {
            return new List<CustomersBaoTdq>()
            {
                new CustomersBaoTdq
                {
                    CustomerBaoTdqid = 1,
                    FullName = "Test1"
                },
                new CustomersBaoTdq
                {
                    CustomerBaoTdqid = 2,
                    FullName = "Test2"
                },
                new CustomersBaoTdq
                {
                    CustomerBaoTdqid = 3,
                    FullName = "Test3"
                }
            };
        }

        // GET api/<Customer>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<Customer>
        [HttpPost]
        public async Task<ActionResult> Post(CustomersBaoTdq customer)
        {
            string customerJson = JsonSerializer.Serialize(customer);

            _logger.LogInformation("*** PUBLISH DATA *** Customer payload: {CustomerJson} into customerQueue", customerJson);

            Uri uri = new Uri("rabbitmq://localhost/CustomerMicroservice");
            var endpoint = await _bus.GetSendEndpoint(uri);
            await endpoint.Send(customer);

            //string messageLog = string.Format("{0} *** PUBLISH DATA *** (customer json string into queue) into customerQueue");
            return Ok(new { message = "Customer sent to queue successfully", customer });
        }

        // PUT api/<Customer>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<Customer>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
