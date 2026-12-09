using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Sessions;

namespace GymManagementSystem.Services.Classes;

public class SessionService : ISessionService
{
    private readonly ISessionRepository _sessionRepository;
    private readonly ITrainerRepository _trainerRepository;
    private readonly IMapper _mapper;

    public SessionService(ISessionRepository sessionRepository, ITrainerRepository trainerRepository,
        IMapper mapper)
    {
        _sessionRepository = sessionRepository;
        _trainerRepository = trainerRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken token = default)
    {
        var sessions = await _sessionRepository.GetAllSessionsWithTrainerAsync(token);
        return _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
    }

    public async Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken token = default)
    {
        var session = await _sessionRepository.GetSessionWithTrainerAsync(id, token);
        return session is null ? null : _mapper.Map<SessionViewModel>(session);
    }

    public async Task<IEnumerable<TrainerSelectListViewModel>> GetTrainersForDropdownAsync(
        CancellationToken token = default)
    {
        var trainers = await _trainerRepository.GetAllAsync(token: token);
        return _mapper.Map<IEnumerable<TrainerSelectListViewModel>>(trainers);
    }

    public async Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken token = default)
    {
        if (model.StartDate <= DateTime.Now) return false;
        if (model.EndDate <= model.StartDate) return false;

        if (!await _trainerRepository.AnyAsync(t => t.Id == model.TrainerId, token)) return false;

        if (await _sessionRepository.AnyAsync(s => s.TrainerId == model.TrainerId
                                                   && s.StartDate < model.EndDate
                                                   && s.EndDate > model.StartDate, token)) return false;

        var session = _mapper.Map<Session>(model);
        session.UpdatedAt = DateTime.Now;

        int result = await _sessionRepository.AddAsync(session, token);
        return result > 0;
    }

    public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken token = default)
    {
        var session = await _sessionRepository.FirstOrDefaultAsync(s => s.Id == id, token: token);
        if (session is null) return null;

        return _mapper.Map<UpdateSessionViewModel>(session);
    }

    public async Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel model,
        CancellationToken token = default)
    {
        var session = await _sessionRepository.FirstOrDefaultAsync(s => s.Id == id, tracking: true, token: token);
        if (session is null) return false;

        if (model.StartDate <= DateTime.Now) return false;
        if (model.EndDate <= model.StartDate) return false;

        if (!await _trainerRepository.AnyAsync(t => t.Id == model.TrainerId, token)) return false;

        if (await _sessionRepository.AnyAsync(s => s.Id != id
                                                   && s.TrainerId == model.TrainerId
                                                   && s.StartDate < model.EndDate
                                                   && s.EndDate > model.StartDate, token)) return false;

        _mapper.Map(model, session);
        int result = await _sessionRepository.UpdateAsync(token);
        return result > 0;
    }

    public async Task<bool> DeleteSessionAsync(int id, CancellationToken token = default)
    {
        var session = await _sessionRepository.FirstOrDefaultAsync(s => s.Id == id, tracking: true, token: token);
        if (session is null) return false;

        return await _sessionRepository.DeleteAsync(session, token) > 0;
    }
}