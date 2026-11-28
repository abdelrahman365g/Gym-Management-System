using System.Linq.Expressions;
using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes;

public class MembershipRepository : IMembershipRepository
{
    private readonly GymDbContext _context;

    public MembershipRepository(GymDbContext context)
    {
        _context = context;
    }

    public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        return await _context.Memberships.AnyAsync(predicate, cancellationToken);
    }
}