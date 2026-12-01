using System.Linq.Expressions;
using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes;

public class MemberRepository : IMemberRepository
{
    private readonly GymDbContext _context;

    public MemberRepository(GymDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken token = default)
    {
        return await _context.Members.AsNoTracking().ToListAsync(token);
    }

    public async Task<Member?> FirstOrDefault(Expression<Func<Member, bool>> predicate, bool tracking = false,
        CancellationToken token = default)
    {
        IQueryable<Member> query = tracking ? _context.Members : _context.Members.AsNoTracking();
        return await query.FirstOrDefaultAsync(predicate, token);
    }

    public async Task<Member?> GetMemberWithMembership(int id, DateTime dateTime, CancellationToken token = default)
    {
        return await _context.Members.AsNoTracking()
            .Include(m => m.Memberships.Where(ms => ms.EndDate >= dateTime).OrderBy(ms => ms.StartDate).Take(1))
            .ThenInclude(ms => ms.Plan).FirstOrDefaultAsync(m => m.Id == id, token);
    }
}