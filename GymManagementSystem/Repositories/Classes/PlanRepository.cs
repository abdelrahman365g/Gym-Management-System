using System.Linq.Expressions;
using GymManagementSystem.Context;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes;

public class PlanRepository : GenericRepository<Plan>, IPlanRepository
{
    private GymDbContext _context;

    public PlanRepository(GymDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Plan>> GetAllPlansAsync(Expression<Func<Plan, bool>>? predicate= null , CancellationToken token = default)
    {
        IQueryable<Plan> query = _context.Plans;
        if (predicate is not null) query = query.Where(predicate);
        return await query.ToListAsync(token);
    }
}