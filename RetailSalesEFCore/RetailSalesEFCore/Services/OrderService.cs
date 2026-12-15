using RetailSalesEFCore.Models;
using RetailSalesEFCore.Repositories.Interfaces;

namespace RetailSalesEFCore.Services;

public class OrderService
{
    private readonly IOrderRepository _orderRepository;

    public OrderService(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task AddAsync(StgOrder order)
    {
        await _orderRepository.AddAsync(order);
    }

    public async Task<List<StgOrder>> GetAllAsync()
    {
        return await _orderRepository.GetAllAsync();
    }

    // Pass the order-specific search request to its repository.
    public async Task<List<StgOrder>> GetByStatusAsync(string status)
    {
        return await _orderRepository.GetByStatusAsync(status);
    }

    public async Task<StgOrder?> GetByIdAsync(int id)
    {
        return await _orderRepository.GetByIdAsync(id);
    }

    public async Task UpdateAsync(StgOrder order)
    {
        await _orderRepository.UpdateAsync(order);
    }

    public async Task DeleteAsync(int id)
    {
        await _orderRepository.DeleteAsync(id);
    }
}
