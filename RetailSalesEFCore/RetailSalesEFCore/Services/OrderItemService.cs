using RetailSalesEFCore.Models;
using RetailSalesEFCore.Repositories.Interfaces;

namespace RetailSalesEFCore.Services;

public class OrderItemService
{
    private readonly IOrderItemRepository _orderItemRepository;

    public OrderItemService(IOrderItemRepository orderItemRepository)
    {
        _orderItemRepository = orderItemRepository;
    }

    public async Task AddAsync(StgOrderitem orderItem)
    {
        await _orderItemRepository.AddAsync(orderItem);
    }

    public async Task<List<StgOrderitem>> GetAllAsync()
    {
        return await _orderItemRepository.GetAllAsync();
    }

    // Forward the order-item-specific search to its repository.
    public async Task<List<StgOrderitem>> GetByOrderIdAsync(int orderId)
    {
        return await _orderItemRepository.GetByOrderIdAsync(orderId);
    }

    public async Task<StgOrderitem?> GetByIdAsync(int id)
    {
        return await _orderItemRepository.GetByIdAsync(id);
    }

    public async Task UpdateAsync(StgOrderitem orderItem)
    {
        await _orderItemRepository.UpdateAsync(orderItem);
    }

    public async Task DeleteAsync(int id)
    {
        await _orderItemRepository.DeleteAsync(id);
    }
}
