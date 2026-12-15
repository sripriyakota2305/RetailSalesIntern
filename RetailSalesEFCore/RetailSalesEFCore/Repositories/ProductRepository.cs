using Microsoft.EntityFrameworkCore;
using RetailSalesEFCore.Data;
using RetailSalesEFCore.Models;
using RetailSalesEFCore.Repositories.Interfaces;

namespace RetailSalesEFCore.Repositories;

// Product-specific database code belongs here.
// Basic CRUD is inherited, so it does not need to be copied here.
public class ProductRepository : Repository<StgProduct>, IProductRepository
{
    public ProductRepository(RetailSalesContext context) : base(context)
    {
    }

    public async Task<List<StgProduct>> GetByCategoryAsync(string category)
    {
        // Keep the product search here; other repositories do not need to change.
        return await _context.StgProducts
            .Where(product => product.Category == category)
            .ToListAsync();
    }
}
