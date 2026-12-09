using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Plans;

namespace GymManagementSystem.Services.Classes;

public class PlanService : IPlanService
{
    private readonly IPlanRepository _planRepository;
    private readonly IMembershipRepository _membershipRepository;

    public PlanService(IPlanRepository planRepository, IMembershipRepository membershipRepository)
    {
        _planRepository = planRepository;
        _membershipRepository = membershipRepository;
    }

    public async Task<IEnumerable<PlanViewModel>> GetAllPlans(CancellationToken token = default)
    {
        var plans = await _planRepository.GetAllAsync(token: token);
        var planViewModels = plans.Select(p => new PlanViewModel
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            DurationDays = p.DurationDays,
            Price = p.Price,
            IsActive = p.IsActive
        }).OrderBy(o => o.DurationDays);
        return planViewModels;
    }

    public async Task<UpdatePlanViewModel?> GetPlanModelAsync(int id, CancellationToken token = default)
    {
        var plan = await _planRepository.GetByIdAsync(id, token: token);
        if (plan is null || !plan.IsActive) return null;

        if (await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, token)) return null;

        return new UpdatePlanViewModel
        {
            Id = plan.Id,
            Name = plan.Name,
            Description = plan.Description,
            DurationDays = plan.DurationDays,
            Price = plan.Price
        };
    }

    public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken token = default)
    {
        var plan = await _planRepository.GetByIdAsync(id, token: token);
        if (plan is null || !plan.IsActive) return false;

        if (await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, token)) return false;

        plan.Price = model.Price;
        plan.DurationDays = model.DurationDays;
        plan.Description = model.Description ?? plan.Description;
        plan.UpdatedAt = DateTime.Now;

        var result = await _planRepository.UpdateAsync(token);
        return result > 0;
    }

    public async Task<bool> ToggleActivationStatusAsync(int id, CancellationToken token = default)
    {
        var plan = await _planRepository.GetByIdAsync(id, token: token);
        if (plan is null ||
            (await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, token)))
            return false;

        plan.IsActive = !plan.IsActive;
        plan.UpdatedAt = DateTime.Now;

        return await _planRepository.UpdateAsync(token) > 0;
    }
}