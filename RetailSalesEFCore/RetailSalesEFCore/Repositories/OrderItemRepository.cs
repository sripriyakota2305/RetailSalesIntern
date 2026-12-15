using Microsoft.EntityFrameworkCore;
using RetailSalesEFCore.Data;
using RetailSalesEFCore.Models;
using RetailSalesEFCore.Repositories.Interfaces;

namespace RetailSalesEFCore.Repositories;

// Shared CRUD is inherited; order-item-specific searches stay here.
public class OrderItemRepository : Repository<StgOrderitem>, IOrderItemRepository
{
    public OrderItemRepository(RetailSalesContext context) : base(context)
    {
    }

    public async Task<List<StgOrderitem>> GetByOrderIdAsync(int orderId)
    {
        return await _context.StgOrderitems
            .Where(item => item.OrderId == orderId)
            .ToListAsync();
    }
}
