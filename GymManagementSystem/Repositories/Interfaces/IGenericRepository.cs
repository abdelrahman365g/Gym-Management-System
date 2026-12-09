using System.Linq.Expressions;
using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Interfaces;

public interface IGenericRepository<TEntity> where TEntity : BaseEntity
{
    Task<IEnumerable<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken token = default);

    Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false,
        CancellationToken token = default);

    Task<int> AddAsync(TEntity entity, CancellationToken token = default);
    Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken token = default);
    Task<int> UpdateAsync(CancellationToken token = default);
    Task<int> DeleteAsync(TEntity entity, CancellationToken token = default);
    Task<TEntity?> GetByIdAsync(int id, bool tracking = false, CancellationToken token = default);
    Task<int> GetCountAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken token = default);
}