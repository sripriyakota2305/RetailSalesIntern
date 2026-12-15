using Microsoft.AspNetCore.Mvc;
using RetailSalesEFCore.Models;
using RetailSalesEFCore.Services;

namespace RetailSalesAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderItemsController : ControllerBase
    {
        private readonly OrderItemService _orderItemService;

        public OrderItemsController(OrderItemService orderItemService)
        {
            _orderItemService = orderItemService;
        }

        // GET: api/OrderItems
        // Retrieves all order items
        [HttpGet]
        public async Task<IActionResult> GetAllOrderItems()
        {
            var items = await _orderItemService.GetAllAsync();
            return Ok(items);
        }

        // GET: api/OrderItems/5
        // Retrieves an order item by ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOrderItemById(int id)
        {
            var item = await _orderItemService.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        // GET: api/OrderItems/by-order/3066
        // Retrieves order items belonging to one order
        [HttpGet("by-order/{orderId:int}")]
        public async Task<IActionResult> GetOrderItemsByOrder(int orderId)
        {
            var items = await _orderItemService.GetByOrderIdAsync(orderId);
            return Ok(items);
        }

        // POST: api/OrderItems
        // Creates an order item
        [HttpPost]
        public async Task<IActionResult> CreateOrderItem(StgOrderitem item)
        {
            await _orderItemService.AddAsync(item);
            return CreatedAtAction(nameof(GetOrderItemById), new { id = item.OrderItemId }, item);
        }

        // PUT: api/OrderItems/5
        // Replaces an order item's information
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateOrderItem(int id, StgOrderitem item)
        {
            if (id != item.OrderItemId) return BadRequest();
            if (await _orderItemService.GetByIdAsync(id) == null) return NotFound();
            await _orderItemService.UpdateAsync(item);
            return NoContent();
        }

        // DELETE: api/OrderItems/5
        // Deletes an order item
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteOrderItem(int id)
        {
            if (await _orderItemService.GetByIdAsync(id) == null) return NotFound();
            await _orderItemService.DeleteAsync(id);
            return NoContent();
        }
    }
}
