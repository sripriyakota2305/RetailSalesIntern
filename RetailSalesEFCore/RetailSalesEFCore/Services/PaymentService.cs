using RetailSalesEFCore.Models;
using RetailSalesEFCore.Repositories.Interfaces;

namespace RetailSalesEFCore.Services;

public class PaymentService
{
    private readonly IPaymentRepository _paymentRepository;

    public PaymentService(IPaymentRepository paymentRepository)
    {
        _paymentRepository = paymentRepository;
    }

    public async Task AddAsync(StgPayment payment)
    {
        await _paymentRepository.AddAsync(payment);
    }

    public async Task<List<StgPayment>> GetAllAsync()
    {
        return await _paymentRepository.GetAllAsync();
    }

    // Forward the payment-specific search to its repository.
    public async Task<List<StgPayment>> GetByOrderIdAsync(int orderId)
    {
        return await _paymentRepository.GetByOrderIdAsync(orderId);
    }

    public async Task<StgPayment?> GetByIdAsync(int id)
    {
        return await _paymentRepository.GetByIdAsync(id);
    }

    public async Task UpdateAsync(StgPayment payment)
    {
        await _paymentRepository.UpdateAsync(payment);
    }

    public async Task DeleteAsync(int id)
    {
        await _paymentRepository.DeleteAsync(id);
    }
}
