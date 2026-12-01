using AutoMapper;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Trainers;

namespace GymManagementSystem.Services.Classes;

public class TrainerService: ITrainerService
{
    private readonly ITrainerRepository _trainerRepository;
    private readonly IMapper _mapper;

    public TrainerService(ITrainerRepository trainerRepository, IMapper mapper)
    {
        _trainerRepository = trainerRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken token = default)
    {
        var trainers = await _trainerRepository.GetAllAsync(token);
        return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
    }

    public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken token = default)
    {
        var trainer = await _trainerRepository.GetByIdAsync(trainerId, tracking: false, token);
        return trainer != null ? _mapper.Map<TrainerDetailsViewModel>(trainer) : null;
    }
}