using RetailSalesEFCore.Models;
using RetailSalesEFCore.Repositories.Interfaces;

namespace RetailSalesEFCore.Services;

public class EmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;

    public EmployeeService(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task AddAsync(StgEmployee employee)
    {
        await _employeeRepository.AddAsync(employee);
    }

    public async Task<List<StgEmployee>> GetAllAsync()
    {
        return await _employeeRepository.GetAllAsync();
    }

    // Forward the employee-specific search to its repository.
    public async Task<List<StgEmployee>> GetByJobTitleAsync(string jobTitle)
    {
        return await _employeeRepository.GetByJobTitleAsync(jobTitle);
    }

    public async Task<StgEmployee?> GetByIdAsync(int id)
    {
        return await _employeeRepository.GetByIdAsync(id);
    }

    public async Task UpdateAsync(StgEmployee employee)
    {
        await _employeeRepository.UpdateAsync(employee);
    }

    public async Task DeleteAsync(int id)
    {
        await _employeeRepository.DeleteAsync(id);
    }
}
