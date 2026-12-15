using RetailSalesEFCore.Models;

namespace RetailSalesEFCore.Repositories.Interfaces;

// Customers use shared CRUD plus these customer-only searches.
public interface ICustomerRepository : IRepository<StgCustomer>
{
    Task<List<StgCustomer>> GetByCityAsync(string city);
    Task<List<StgCustomer>> GetSortedByNameAsync();
}
