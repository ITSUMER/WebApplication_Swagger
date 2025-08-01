using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data.Inventory;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        
        [HttpGet]
        public ActionResult<List<Customer>> GetAllCustomers()
        {
            return Ok(InventoryData.Customers);
        }

        
    }
}
