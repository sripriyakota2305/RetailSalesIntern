using Microsoft.AspNetCore.Mvc;
using RetailSalesEFCore.Models;
using RetailSalesEFCore.Services;

namespace RetailSalesAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly PaymentService _paymentService;

        public PaymentsController(PaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        // GET: api/Payments
        // Retrieves all payments
        [HttpGet]
        public async Task<IActionResult> GetAllPayments()
        {
            var payments = await _paymentService.GetAllAsync();
            return Ok(payments);
        }

        // GET: api/Payments/5
        // Retrieves a payment by ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetPaymentById(int id)
        {
            var payment = await _paymentService.GetByIdAsync(id);
            if (payment == null) return NotFound();
            return Ok(payment);
        }

        // GET: api/Payments/by-order/3066
        // Retrieves payments belonging to one order
        [HttpGet("by-order/{orderId:int}")]
        public async Task<IActionResult> GetPaymentsByOrder(int orderId)
        {
            var payments = await _paymentService.GetByOrderIdAsync(orderId);
            return Ok(payments);
        }

        // POST: api/Payments
        // Creates a payment
        [HttpPost]
        public async Task<IActionResult> CreatePayment(StgPayment payment)
        {
            await _paymentService.AddAsync(payment);
            return CreatedAtAction(nameof(GetPaymentById), new { id = payment.PaymentId }, payment);
        }

        // PUT: api/Payments/5
        // Replaces a payment's information
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdatePayment(int id, StgPayment payment)
        {
            if (id != payment.PaymentId) return BadRequest();
            if (await _paymentService.GetByIdAsync(id) == null) return NotFound();
            await _paymentService.UpdateAsync(payment);
            return NoContent();
        }

        // DELETE: api/Payments/5
        // Deletes a payment
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeletePayment(int id)
        {
            if (await _paymentService.GetByIdAsync(id) == null) return NotFound();
            await _paymentService.DeleteAsync(id);
            return NoContent();
        }
    }
}
