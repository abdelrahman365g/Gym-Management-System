using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes;

public class SessionRepository : GenericRepository<Session>, ISessionRepository
{
    public SessionRepository(GymDbContext context) : base(context)
    {
    }

    public async Task<List<Session>> GetAllSessionsWithTrainerAsync(CancellationToken token = default)
    {
        return await _dbSet.AsNoTracking()
            .Include(s => s.Trainer)
            .OrderBy(s => s.StartDate)
            .ToListAsync(token);
    }

    public async Task<Session?> GetSessionWithTrainerAsync(int id, CancellationToken token = default)
    {
        return await _dbSet.AsNoTracking()
            .Include(s => s.Trainer)
            .FirstOrDefaultAsync(s => s.Id == id, token);
    }
}
