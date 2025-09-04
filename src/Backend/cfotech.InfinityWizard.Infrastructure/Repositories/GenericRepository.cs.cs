using cfotech.InfinityWizard.Infrastructure.Context;
using cfotech.InfinityWizard.Infrastructure.Entities;
using cfotech.InfinityWizard.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using pfr.poc.Infrastructure;
using System.Linq;
using System.Linq.Expressions;

namespace pfr.poc.Infrastructure.Repositories;

public abstract class GenericRepository<TEntity> : IGenericRepository<TEntity>, IDisposable where TEntity : class
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<TEntity> _dbSet;
    protected readonly ILogger _logger;

    private bool disposed = false;

    protected virtual void Dispose(bool disposing)
    {
        if (!this.disposed && disposing)
            _context.Dispose();

        this.disposed = true;
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected GenericRepository(AppDbContext context, ILogger logger)
    {
        _context = context;
        _dbSet = context.Set<TEntity>();
        _logger = logger;
    }

    public virtual async Task<List<TEntity>> GetAsync(
        Expression<Func<TEntity, bool>>? filter = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        params Expression<Func<TEntity, object>>[] includes)
    {
        try
        {
            IQueryable<TEntity> query = _dbSet;

            if (filter != null)
                query = query.Where(filter);

            if (includes != null)
                foreach (var include in includes)
                    query = query.Include(include);

            if (orderBy != null)
                return await orderBy(query).ToListAsync();

            return await query.ToListAsync();
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, $"Error in {nameof(GetAsync)}");
            throw;
        }
    }

    public virtual async Task<List<TEntity>> GetAllAsync()
    {
        try
        {
            return await _dbSet.ToListAsync();
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, $"Error in {nameof(GetAllAsync)}");
            throw;
        }
    }

    public virtual async Task<TEntity?> GetByIdAsync(long id)
    {
        try
        {
            return await _dbSet.FindAsync(id);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, $"Error in {nameof(GetByIdAsync)}");
            throw;
        }
    }

    public virtual async Task<TEntity?> GetByIdAsync(Guid id)
    {
        try
        {
            return await _dbSet.FindAsync(id);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, $"Error in {nameof(GetByIdAsync)}");
            throw;
        }
    }

    public virtual async Task<TEntity?> GetByIdAsync(TEntity entity)
    {
        try
        {
            throw new NotImplementedException();
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, $"Error in {nameof(GetByIdAsync)}");
            throw;
        }
    }

    public virtual async Task InsertAsync(TEntity entity)
    {
        try
        {
            await _dbSet.AddAsync(entity);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, $"Error in {nameof(InsertAsync)}");
            throw;
        }
    }

    public virtual void Insert(TEntity entity)
    {
        try
        {
            _dbSet.Add(entity);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, $"Error in {nameof(Insert)}");
            throw;
        }
    }

    public virtual async Task DeleteAsync(long id)
    {
        try
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity != null)
                _dbSet.Remove(entity);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, $"Error in {nameof(DeleteAsync)}");
            throw;
        }
    }

    public virtual async Task DeleteAsync(Guid id)
    {
        try
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity != null)
                _dbSet.Remove(entity);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, $"Error in {nameof(DeleteAsync)}");
            throw;
        }
    }

    public virtual async Task DeleteAsync(TEntity entity)
    {
        try
        {
            throw new NotImplementedException();
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, $"Error in {nameof(DeleteAsync)}");
            throw;
        }
    }

    public virtual void Update(TEntity entityToUpdate)
    {
        try
        {
            _dbSet.Update(entityToUpdate);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, $"Error in {nameof(Update)}");
            throw;
        }
    }

    public virtual async Task<List<TEntity>> GetByPredicateAsync(Expression<Func<TEntity, bool>> predicate)
    {
        try
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, $"Error in {nameof(GetByPredicateAsync)}");
            throw;
        }
    }
}
