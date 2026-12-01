using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes;

public class TrainerRepository : ITrainerRepository
{
    private readonly GymDbContext _context;

    public TrainerRepository(GymDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken token = default)
    {
        return await _context.Trainers.AsNoTracking().ToListAsync(token);
    }

    public async Task<Trainer?> GetByIdAsync(int id, bool tracking = false, CancellationToken token = default)
    {
        IQueryable<Trainer> query = tracking ? _context.Trainers : _context.Trainers.AsNoTracking();
        return await query.FirstOrDefaultAsync(x => x.Id == id, token);
    }
}