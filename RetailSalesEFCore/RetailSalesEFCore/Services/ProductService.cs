using RetailSalesEFCore.Models;
using RetailSalesEFCore.Repositories.Interfaces;

namespace RetailSalesEFCore.Services;

public class ProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task AddAsync(StgProduct product)
    {
        await _productRepository.AddAsync(product);
    }

    public async Task<List<StgProduct>> GetAllAsync()
    {
        return await _productRepository.GetAllAsync();
    }

    // Pass the product-specific search request to its repository.
    public async Task<List<StgProduct>> GetByCategoryAsync(string category)
    {
        return await _productRepository.GetByCategoryAsync(category);
    }

    public async Task<StgProduct?> GetByIdAsync(int id)
    {
        return await _productRepository.GetByIdAsync(id);
    }

    public async Task UpdateAsync(StgProduct product)
    {
        await _productRepository.UpdateAsync(product);
    }

    public async Task DeleteAsync(int id)
    {
        await _productRepository.DeleteAsync(id);
    }
}
