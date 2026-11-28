using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Interfaces;

public interface IPlanRepository
{
    Task<IEnumerable<Plan>> GetPlans(CancellationToken cancellationToken = default);
    Task<Plan?> GetPlanById(int id, CancellationToken cancellationToken = default);
    Task<int> UpdateAsync(CancellationToken cancellationToken = default);
}