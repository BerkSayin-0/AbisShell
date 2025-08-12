using Abis.Shell.Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Abis.Shell.Data.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly AbisDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(AbisDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    //  Async metotlar
    public virtual async Task<T?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);
    public virtual async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.ToListAsync();
    public virtual async Task<T?> GetAsync(Expression<Func<T, bool>> predicate) => await _dbSet.FirstOrDefaultAsync(predicate);
    public virtual async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);
    public virtual Task UpdateAsync(T entity)
    {
        _dbSet.Update(entity);
        return Task.CompletedTask;
    }
    public virtual Task DeleteAsync(T entity)
    {
        _dbSet.Remove(entity);
        return Task.CompletedTask;
    }
    public virtual async Task SaveAsync() => await _context.SaveChangesAsync();

    //  Sync metotlar
    public virtual T? Get(Expression<Func<T, bool>> predicate) => _dbSet.FirstOrDefault(predicate);
    public virtual T? GetById(int id) => _dbSet.Find(id);
    public virtual IQueryable<T> GetAll() => _dbSet.AsQueryable();
    public virtual void Add(T entity) => _dbSet.Add(entity);
    public virtual void Update(T entity) => _dbSet.Update(entity);
    public virtual void Delete(T entity) => _dbSet.Remove(entity);
    public virtual void Save() => _context.SaveChanges();
}
