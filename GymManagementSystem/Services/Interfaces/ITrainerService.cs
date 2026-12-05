using GymManagementSystem.ViewModels.Members;
using GymManagementSystem.ViewModels.Trainers;

namespace GymManagementSystem.Services.Interfaces;

public interface ITrainerService
{
    Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken token = default);
    Task<TrainerViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken token = default);
    Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken token = default);
    Task<UpdateTrainerViewModel?> GetTrainerToUpdateAsync(int trainerId, CancellationToken token = default);
    Task<bool> UpdateTrainerAsync(int id, UpdateTrainerViewModel model, CancellationToken token = default);
    Task<bool> DeleteTrainerAsync(int id, CancellationToken token = default);
}