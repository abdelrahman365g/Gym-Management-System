using GymManagementSystem.ViewModels.Plans;

namespace GymManagementSystem.Services.Interfaces;

public interface IPlanService
{
    Task<IEnumerable<PlanViewModel>> GetAllPlans(CancellationToken token = default);
    Task<UpdatePlanViewModel?> GetPlanModelAsync(int id, CancellationToken token = default);
    Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken token = default);
    Task<bool> ToggleActivationStatusAsync(int id, CancellationToken token = default);
}