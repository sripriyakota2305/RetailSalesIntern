using RetailSalesEFCore.Models;

namespace RetailSalesEFCore.Repositories.Interfaces;

// Orders use shared CRUD; order-only queries can go here.
public interface IOrderRepository : IRepository<StgOrder>
{
    // This search is only about orders, so its declaration stays here.
    Task<List<StgOrder>> GetByStatusAsync(string status);
}
