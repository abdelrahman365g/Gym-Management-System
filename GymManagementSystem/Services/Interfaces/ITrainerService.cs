using GymManagementSystem.ViewModels.Trainers;

namespace GymManagementSystem.Services.Interfaces;

public interface ITrainerService
{
    Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken token = default);
    Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken token = default);
}