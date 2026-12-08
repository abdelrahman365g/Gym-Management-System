using System.Linq.Expressions;
using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes;

public class MemberRepository : GenericRepository<Member>, IMemberRepository
{
    private readonly GymDbContext _context;

    public MemberRepository(GymDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<Member?> GetMemberWithMembership(int id, DateTime dateTime, CancellationToken token = default)
    {
        return await _context.Members.AsNoTracking()
            .Include(m => m.Memberships.Where(ms => ms.EndDate >= dateTime).OrderBy(ms => ms.StartDate).Take(1))
            .ThenInclude(ms => ms.Plan).FirstOrDefaultAsync(m => m.Id == id, token);
    }

    public Task<string?> GetPhotoAsync(int memberId, CancellationToken token = default)
    {
        return _dbSet.AsNoTracking().Where(m => m.Id == memberId).Select(m => m.Photo).FirstOrDefaultAsync(token);
    }
}