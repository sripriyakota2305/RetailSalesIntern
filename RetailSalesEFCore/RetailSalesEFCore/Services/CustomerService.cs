
using RetailSalesEFCore.Models;
using RetailSalesEFCore.Repositories.Interfaces;

namespace RetailSalesEFCore.Services;

public class CustomerService
{
    private readonly ICustomerRepository _customerRepository;

    public CustomerService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    // ADD CUSTOMER
    public async Task AddAsync(StgCustomer customer)
    {
        await _customerRepository.AddAsync(customer);
    }

    // GET ALL CUSTOMERS
    public async Task<List<StgCustomer>> GetAllAsync()
    {
        return await _customerRepository.GetAllAsync();
    }

    // GET CUSTOMER BY ID
    public async Task<StgCustomer?> GetByIdAsync(int customerId)
    {
        return await _customerRepository.GetByIdAsync(customerId);
    }

    // UPDATE CUSTOMER CITY
    public async Task UpdateAsync(int customerId, string newCity)
    {
        var customer = await _customerRepository.GetByIdAsync(customerId);

        if (customer != null)
        {
            customer.City = newCity;
            await _customerRepository.UpdateAsync(customer);
        }
    }

    // UPDATE CUSTOMER
    public async Task UpdateAsync(StgCustomer customer)
    {
        await _customerRepository.UpdateAsync(customer);
    }

    // DELETE CUSTOMER
    public async Task DeleteAsync(int customerId)
    {
        await _customerRepository.DeleteAsync(customerId);
    }

    // GET CUSTOMERS BY CITY
    public async Task<List<StgCustomer>> GetCustomersByCityAsync(string city)
    {
        return await _customerRepository.GetByCityAsync(city);
    }

    // GET CUSTOMERS SORTED BY NAME
    public async Task<List<StgCustomer>> GetCustomersSortedByNameAsync()
    {
        return await _customerRepository.GetSortedByNameAsync();
    }
}
