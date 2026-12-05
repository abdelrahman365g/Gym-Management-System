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
}