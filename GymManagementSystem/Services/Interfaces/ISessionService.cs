using GymManagementSystem.ViewModels.Sessions;

namespace GymManagementSystem.Services.Interfaces;

public interface ISessionService
{
    Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken token = default);
    Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken token = default);
    Task<IEnumerable<TrainerSelectListViewModel>> GetTrainersForDropdownAsync(CancellationToken token = default);
    Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken token = default);
    Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken token = default);
    Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken token = default);
    Task<bool> DeleteSessionAsync(int id, CancellationToken token = default);
}
