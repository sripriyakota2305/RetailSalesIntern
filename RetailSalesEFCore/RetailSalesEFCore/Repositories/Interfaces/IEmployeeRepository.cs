using RetailSalesEFCore.Models;

namespace RetailSalesEFCore.Repositories.Interfaces;

// Employee CRUD is shared; this is the employee-only search.
public interface IEmployeeRepository : IRepository<StgEmployee>
{
    Task<List<StgEmployee>> GetByJobTitleAsync(string jobTitle);
}
