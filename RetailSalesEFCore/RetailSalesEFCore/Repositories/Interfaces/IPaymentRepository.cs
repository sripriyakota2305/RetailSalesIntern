using RetailSalesEFCore.Models;

namespace RetailSalesEFCore.Repositories.Interfaces;

// Payment CRUD is shared; this is the payment-specific search.
public interface IPaymentRepository : IRepository<StgPayment>
{
    Task<List<StgPayment>> GetByOrderIdAsync(int orderId);
}
