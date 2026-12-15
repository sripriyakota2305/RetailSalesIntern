using RetailSalesEFCore.Models;

namespace RetailSalesEFCore.Repositories.Interfaces;

// Order-item CRUD is shared; this is the order-item-specific search.
public interface IOrderItemRepository : IRepository<StgOrderitem>
{
    Task<List<StgOrderitem>> GetByOrderIdAsync(int orderId);
}
