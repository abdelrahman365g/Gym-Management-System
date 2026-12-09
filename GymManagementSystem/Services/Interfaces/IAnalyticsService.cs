using GymManagementSystem.ViewModels.Analytics;

namespace GymManagementSystem.Services.Interfaces;

public interface IAnalyticsService
{
    Task<AnalyticsViewModel> GetAnalyticsAsync(CancellationToken token);
}