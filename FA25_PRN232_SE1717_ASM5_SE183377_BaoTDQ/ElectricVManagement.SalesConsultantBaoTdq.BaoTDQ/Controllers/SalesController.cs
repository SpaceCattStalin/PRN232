using ElectricVManagement.BusinessObject.Shared.Models.BaoTDQ;
using Microsoft.AspNetCore.Mvc;

namespace ElectricVManagement.SalesConsultantBaoTdq.Microservices.BaoTDQ.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesController : ControllerBase
    {
        private List<SaleConsultantBaoTdq> sales = new List<SaleConsultantBaoTdq>();
        public SalesController()
        {
            sales.AddRange(new SaleConsultantBaoTdq[] {
                new SaleConsultantBaoTdq
                {
                    SalesConsultantId = 1,
                    FullName = "Consultant A",
                    Email = "consultantA@email.com",
                    PhoneNumber = "123-456-7890"
                },
                new SaleConsultantBaoTdq
                {
                    SalesConsultantId = 2,
                    FullName = "Consultant B",
                    Email = "consultantB@email.com",
                    PhoneNumber = "987-654-3210"
                }
            });
        }
        // GET: api/<SalesController>
        [HttpGet]
        public IEnumerable<SaleConsultantBaoTdq> Get()
        {
            return sales;
        }

        // GET api/<SalesController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<SalesController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<SalesController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<SalesController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
