using RetailSalesEFCore.Models;

namespace RetailSalesEFCore.Repositories.Interfaces;

// Product-only queries can be declared here.
// Shared CRUD methods come from IRepository<StgProduct>.
public interface IProductRepository : IRepository<StgProduct>
{
    // This search is only about products, so its declaration stays here.
    Task<List<StgProduct>> GetByCategoryAsync(string category);
}
