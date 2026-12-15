using Microsoft.AspNetCore.Mvc;
using RetailSalesEFCore.Models;
using RetailSalesEFCore.Services;

namespace RetailSalesAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly OrderService _orderService;

        public OrdersController(OrderService orderService)
        {
            _orderService = orderService;
        }

        // GET: api/Orders
        // Retrieves all orders
        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _orderService.GetAllAsync();
            return Ok(orders);
        }

        // GET: api/Orders/5
        // Retrieves an order by ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var order = await _orderService.GetByIdAsync(id);
            if (order == null) return NotFound();
            return Ok(order);
        }

        // GET: api/Orders/by-status/Completed
        // Retrieves orders with one status
        [HttpGet("by-status/{status}")]
        public async Task<IActionResult> GetOrdersByStatus(string status)
        {
            var orders = await _orderService.GetByStatusAsync(status);
            return Ok(orders);
        }

        // POST: api/Orders
        // Creates an order
        [HttpPost]
        public async Task<IActionResult> CreateOrder(StgOrder order)
        {
            await _orderService.AddAsync(order);
            return CreatedAtAction(nameof(GetOrderById), new { id = order.OrderId }, order);
        }

        // PUT: api/Orders/5
        // Replaces an order's information
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateOrder(int id, StgOrder order)
        {
            if (id != order.OrderId) return BadRequest();
            if (await _orderService.GetByIdAsync(id) == null) return NotFound();
            await _orderService.UpdateAsync(order);
            return NoContent();
        }

        // DELETE: api/Orders/5
        // Deletes an order
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            if (await _orderService.GetByIdAsync(id) == null) return NotFound();
            await _orderService.DeleteAsync(id);
            return NoContent();
        }
    }
}
