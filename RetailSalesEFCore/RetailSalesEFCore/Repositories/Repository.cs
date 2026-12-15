using Microsoft.EntityFrameworkCore;
using RetailSalesEFCore.Data;
using RetailSalesEFCore.Repositories.Interfaces;

namespace RetailSalesEFCore.Repositories;

// T is the model type. For products, T is StgProduct.
// This class keeps the CRUD code that is the same for every table.
public class Repository<T> : IRepository<T> where T : class
{
    // The context connects the repository to EF Core and the database.
    protected readonly RetailSalesContext _context;

    // This is the DbSet for T, such as StgProducts when T is StgProduct.
    protected readonly DbSet<T> _dbSet;

    public Repository(RetailSalesContext context)
    {
        _context = context;
        // Ask the context for the set that matches this model type.
        _dbSet = context.Set<T>();
    }

    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        // Save the new row to the database.
        await _context.SaveChangesAsync();
    }

    public async Task<List<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task UpdateAsync(T entity)
    {
        _dbSet.Update(entity);
        // Save the changes to the database.
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _dbSet.FindAsync(id);

        if (entity != null)
        {
            _dbSet.Remove(entity);
            // Save the deletion to the database.
            await _context.SaveChangesAsync();
        }
    }
}
