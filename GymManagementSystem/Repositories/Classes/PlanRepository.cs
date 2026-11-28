using GymManagementSystem.Context;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes;

public class PlanRepository : IPlanRepository
{
    private GymDbContext _context;

    public PlanRepository(GymDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Plan>> GetPlans(CancellationToken cancellationToken = default)
    {
        return await _context.Plans.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<Plan?> GetPlanById(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Plans.FindAsync([id], cancellationToken);
    }

    public async Task<int> UpdateAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException e)
        {
            Console.WriteLine(e);
            return 0;
        }
    }
}
