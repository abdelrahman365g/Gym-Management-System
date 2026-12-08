using System.Linq.Expressions;
using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Interfaces;

public interface IPlanRepository : IGenericRepository<Plan>
{
    Task<IEnumerable<Plan>> GetAllPlansAsync(Expression<Func<Plan, bool>> predicate, CancellationToken token = default);
}