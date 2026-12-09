using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Analytics;

namespace GymManagementSystem.Services.Classes;

public class AnalyticsService : IAnalyticsService
{
    private readonly IGenericRepository<Member> _memberRepository;
    private readonly IGenericRepository<Trainer> _trainerRepository;
    private readonly IGenericRepository<Session> _sessionRepository;
    private readonly IGenericRepository<Plan> _planRepository;

    public AnalyticsService(IGenericRepository<Member> memberRepository, IGenericRepository<Trainer> trainerRepository,
        IGenericRepository<Session> sessionRepository, IGenericRepository<Plan> planRepository)
    {
        _memberRepository = memberRepository;
        _trainerRepository = trainerRepository;
        _sessionRepository = sessionRepository;
        _planRepository = planRepository;
    }

    public async Task<AnalyticsViewModel> GetAnalyticsAsync(CancellationToken token)
    {
        var now = DateTime.Now;
        var activePlans = await _planRepository.GetAllAsync(p => p.IsActive, token);

        return new AnalyticsViewModel
        {
            TotalMembers = await _memberRepository.GetCountAsync(token: token),
            ActiveMembers =
                await _memberRepository.GetCountAsync(
                    m => m.Memberships.Any(s => s.StartDate <= now && s.EndDate >= now), token: token),
            TotalTrainers = await _trainerRepository.GetCountAsync(token: token),
            UpcomingSessions = await _sessionRepository.GetCountAsync(s => s.StartDate > now, token: token),
            OngoingSessions = await _sessionRepository.GetCountAsync(s => s.StartDate <= now && s.EndDate >= now, token: token),
            CompletedSessions = await _sessionRepository.GetCountAsync(s => s.EndDate < now, token: token),
            ActivePlans = activePlans.Count(),
        };
    }
}