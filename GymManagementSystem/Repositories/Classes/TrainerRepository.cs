using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes;

public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
{
    private readonly GymDbContext _context;

    public TrainerRepository(GymDbContext context) : base(context)
    {
        _context = context;
    }
}