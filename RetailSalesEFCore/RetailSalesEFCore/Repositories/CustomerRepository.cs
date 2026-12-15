using Microsoft.EntityFrameworkCore;
using RetailSalesEFCore.Data;
using RetailSalesEFCore.Models;
using RetailSalesEFCore.Repositories.Interfaces;

namespace RetailSalesEFCore.Repositories;

// Reuse shared CRUD; keep customer-only searches here.
public class CustomerRepository : Repository<StgCustomer>, ICustomerRepository
{
    public CustomerRepository(RetailSalesContext context) : base(context)
    {
    }

    public async Task<List<StgCustomer>> GetByCityAsync(string city)
    {
        // This search is specific to customers.
        return await _context.StgCustomers
            .Where(customer => customer.City == city)
            .ToListAsync();
    }

    public async Task<List<StgCustomer>> GetSortedByNameAsync()
    {
        // This sort is specific to customers.
        return await _context.StgCustomers
            .OrderBy(customer => customer.CustomerName)
            .ToListAsync();
    }
}
