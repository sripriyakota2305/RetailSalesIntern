namespace RetailSalesEFCore.Repositories.Interfaces;

// Every repository shares these basic database operations.
// Keeping the method list here avoids repeating it for each table.
public interface IRepository<T> where T : class
{
    Task AddAsync(T entity);
    Task<List<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task UpdateAsync(T entity);
    Task DeleteAsync(int id);
}
