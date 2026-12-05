using System.Linq.Expressions;
using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes;

public class MembershipRepository : GenericRepository<Membership>, IMembershipRepository
{
    private readonly GymDbContext _context;

    public MembershipRepository(GymDbContext context) : base(context)
    {
        _context = context;
    }


    public async Task<List<Membership>> GetAllMembershipsWithMemberAndPlans(
        Expression<Func<Membership, bool>>? predicate = null, CancellationToken token = default)
    {
        IQueryable<Membership> query = _context.Memberships.AsNoTracking()
            .Include(m => m.Plan)
            .Include(m => m.Member);

        if (predicate is not null) query = query.Where(predicate);

        return await query.OrderBy(m => m.StartDate).ToListAsync(token);
    }
}