using System.Linq.Expressions;
using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes;

public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
{
    protected readonly GymDbContext _context;
    protected readonly DbSet<TEntity> _dbSet;

    public GenericRepository(GymDbContext context)
    {
        _context = context;
        _dbSet = context.Set<TEntity>();
    }

    public async Task<IEnumerable<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>>? predicate = null,
        CancellationToken token = default)
    {
        IQueryable<TEntity> query = _dbSet.AsNoTracking();
        if (predicate is not null) query = query.Where(predicate);
        return await query.ToListAsync(token);
    }

    public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false,
        CancellationToken token = default)
    {
        IQueryable<TEntity> query = tracking ? _dbSet : _dbSet.AsNoTracking();
        return await query.FirstOrDefaultAsync(predicate, token);
    }

    public async Task<int> AddAsync(TEntity entity, CancellationToken token = default)
    {
        _dbSet.Add(entity);
        return await SaveChangesAsync(token);
    }

    public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken token = default)
    {
        return await _dbSet.AnyAsync(predicate, token);
    }

    public async Task<int> UpdateAsync(CancellationToken token = default)
    {
        return await SaveChangesAsync(token);
    }

    public async Task<int> DeleteAsync(TEntity entity, CancellationToken token = default)
    {
        _dbSet.Remove(entity);
        return await SaveChangesAsync(token);
    }

    public async Task<TEntity?> GetByIdAsync(int id, bool tracking = false, CancellationToken token = default)
    {
        return await _dbSet.FindAsync([id], token);
    }

    public Task<int> GetCountAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken token = default)
        => predicate is null
            ? _dbSet.AsNoTracking().CountAsync(token)
            : _dbSet.AsNoTracking().CountAsync(predicate, token);


    private async Task<int> SaveChangesAsync(CancellationToken token = default)
    {
        try
        {
            return await _context.SaveChangesAsync(token);
        }
        catch (DbUpdateException e)
        {
            Console.WriteLine(e);
            return 0;
        }
    }
}