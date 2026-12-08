using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Interfaces;

public interface ISessionRepository : IGenericRepository<Session>
{
    Task<List<Session>> GetAllSessionsWithTrainerAsync(CancellationToken token = default);
    Task<Session?> GetSessionWithTrainerAsync(int id, CancellationToken token = default);
}
