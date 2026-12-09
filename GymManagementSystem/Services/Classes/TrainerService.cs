using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Trainers;

namespace GymManagementSystem.Services.Classes;

public class TrainerService : ITrainerService
{
    private readonly ITrainerRepository _trainerRepository;
    private readonly IMapper _mapper;
    private readonly IMembershipRepository _membershipRepository;

    public TrainerService(ITrainerRepository trainerRepository, IMapper mapper,
        IMembershipRepository membershipRepository)
    {
        _trainerRepository = trainerRepository;
        _mapper = mapper;
        _membershipRepository = membershipRepository;
    }

    public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken token = default)
    {
        var trainers = await _trainerRepository.GetAllAsync(token: token);
        return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
    }

    public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken token = default)
    {
        var trainer = await _trainerRepository.FirstOrDefaultAsync(x => x.Id == trainerId, tracking: false, token);
        return trainer != null ? _mapper.Map<TrainerViewModel>(trainer) : null;
    }

    public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken token = default)
    {
        bool isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-24);
        if (!isOldEnough) return false;

        if (await _trainerRepository.AnyAsync(t => t.Email == model.Email, token)) return false;
        if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone, token)) return false;

        var trainer = _mapper.Map<Trainer>(model);
        int result = await _trainerRepository.AddAsync(trainer, token);
        return result > 0;
    }

    public async Task<UpdateTrainerViewModel?> GetTrainerToUpdateAsync(int trainerId, CancellationToken token = default)
    {
        var trainer = await _trainerRepository.FirstOrDefaultAsync(x => x.Id == trainerId, tracking: false, token);
        return trainer != null ? _mapper.Map<UpdateTrainerViewModel>(trainer) : null;
    }

    public async Task<bool> UpdateTrainerAsync(int id, UpdateTrainerViewModel model, CancellationToken token = default)
    {
        var trainer = await _trainerRepository.FirstOrDefaultAsync(x => x.Id == id, tracking: true, token);
        if (trainer == null) return false;

        if (await _trainerRepository.AnyAsync(t => t.Email == model.Email && t.Id != id, token)) return false;
        if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone && t.Id != id, token)) return false;

        _mapper.Map(model, trainer);
        int result = await _trainerRepository.UpdateAsync(token);
        return result > 0;
    }

    public async Task<bool> DeleteTrainerAsync(int id, CancellationToken token = default)
    {
        var member = await _trainerRepository.FirstOrDefaultAsync(m => m.Id == id, tracking: true, token: token);
        if (member is null) return false;

        var dateTimeNow = DateTime.Now;
        var hasActiveMembership =
            await _membershipRepository.AnyAsync(t => t.Id == id && t.EndDate > dateTimeNow, token);
        if (hasActiveMembership) return false;

        return await _trainerRepository.DeleteAsync(member, token) > 0;
    }
}