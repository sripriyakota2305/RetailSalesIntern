using Microsoft.EntityFrameworkCore;
using RetailSalesEFCore.Data;
using RetailSalesEFCore.Models;
using RetailSalesEFCore.Repositories.Interfaces;

namespace RetailSalesEFCore.Repositories;

// Shared CRUD is inherited; payment-specific searches stay here.
public class PaymentRepository : Repository<StgPayment>, IPaymentRepository
{
    public PaymentRepository(RetailSalesContext context) : base(context)
    {
    }

    public async Task<List<StgPayment>> GetByOrderIdAsync(int orderId)
    {
        return await _context.StgPayments
            .Where(payment => payment.OrderId == orderId)
            .ToListAsync();
    }
}
