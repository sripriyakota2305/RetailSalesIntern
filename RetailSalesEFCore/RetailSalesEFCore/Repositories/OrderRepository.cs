using Microsoft.EntityFrameworkCore;
using RetailSalesEFCore.Data;
using RetailSalesEFCore.Models;
using RetailSalesEFCore.Repositories.Interfaces;

namespace RetailSalesEFCore.Repositories;

// Order-specific database code belongs here.
// Basic CRUD is inherited, so it does not need to be copied here.
public class OrderRepository : Repository<StgOrder>, IOrderRepository
{
    public OrderRepository(RetailSalesContext context) : base(context)
    {
    }

    public async Task<List<StgOrder>> GetByStatusAsync(string status)
    {
        // Keep the order search here; other repositories do not need to change.
        return await _context.StgOrders
            .Where(order => order.OrderStatus == status)
            .ToListAsync();
    }
}
