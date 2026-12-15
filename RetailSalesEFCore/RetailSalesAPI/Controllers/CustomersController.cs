using Microsoft.AspNetCore.Mvc;
using RetailSalesEFCore.Models;
using RetailSalesEFCore.Services;

namespace RetailSalesAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly CustomerService _customerService;

        public CustomersController(CustomerService customerService)
        {
            _customerService = customerService;
        }

        // GET: api/Customers
        // Retrieves all customers
        [HttpGet]
        public async Task<IActionResult> GetAllCustomers()
        {
            var customers = await _customerService.GetAllAsync();
            return Ok(customers);
        }

        // GET: api/Customers/5
        // Retrieves a customer by ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCustomerById(int id)
        {
            var customer = await _customerService.GetByIdAsync(id);
            if (customer == null) return NotFound();
            return Ok(customer);
        }

        // GET: api/Customers/by-city/Hyderabad
        // Retrieves customers from one city
        [HttpGet("by-city/{city}")]
        public async Task<IActionResult> GetCustomersByCity(string city)
        {
            var customers = await _customerService.GetCustomersByCityAsync(city);
            return Ok(customers);
        }

        // GET: api/Customers/sorted-by-name
        // Retrieves customers sorted by name
        [HttpGet("sorted-by-name")]
        public async Task<IActionResult> GetCustomersSortedByName()
        {
            var customers = await _customerService.GetCustomersSortedByNameAsync();
            return Ok(customers);
        }

        // POST: api/Customers
        // Creates a customer
        [HttpPost]
        public async Task<IActionResult> CreateCustomer(StgCustomer customer)
        {
            await _customerService.AddAsync(customer);
            return CreatedAtAction(nameof(GetCustomerById), new { id = customer.CustomerId }, customer);
        }

        // PUT: api/Customers/5
        // Replaces a customer's information
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateCustomer(int id, StgCustomer customer)
        {
            if (id != customer.CustomerId) return BadRequest();
            if (await _customerService.GetByIdAsync(id) == null) return NotFound();
            await _customerService.UpdateAsync(customer);
            return NoContent();
        }

        // DELETE: api/Customers/5
        // Deletes a customer
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            if (await _customerService.GetByIdAsync(id) == null) return NotFound();
            await _customerService.DeleteAsync(id);
            return NoContent();
        }
    }
}
