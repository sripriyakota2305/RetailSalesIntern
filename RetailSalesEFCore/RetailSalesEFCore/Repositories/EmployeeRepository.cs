using Microsoft.EntityFrameworkCore;
using RetailSalesEFCore.Data;
using RetailSalesEFCore.Models;
using RetailSalesEFCore.Repositories.Interfaces;

namespace RetailSalesEFCore.Repositories;

// Shared CRUD is inherited; employee-specific searches stay here.
public class EmployeeRepository : Repository<StgEmployee>, IEmployeeRepository
{
    public EmployeeRepository(RetailSalesContext context) : base(context)
    {
    }

    public async Task<List<StgEmployee>> GetByJobTitleAsync(string jobTitle)
    {
        return await _context.StgEmployees
            .Where(employee => employee.JobTitle == jobTitle)
            .ToListAsync();
    }
}
