using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Interfaces;

public interface ITrainerRepository
{
    Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken token = default);
    Task<Trainer?> GetByIdAsync(int id, bool tracking = false,CancellationToken token = default);
}