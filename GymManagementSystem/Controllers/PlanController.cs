using GymManagementSystem.Models;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers;

public class PlanController : Controller
{
    private readonly IPlanRepository _planRepository;
    private readonly IMembershipRepository _membershipRepository;

    public PlanController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
    {
        _planRepository = planRepository;
        _membershipRepository = membershipRepository;
    }

    public async Task<IActionResult> Index()
    {
        var plans = await _planRepository.GetPlans();
        return View(plans);
    }

    [HttpGet]
    public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken cancellationToken)
    {
        var plan = await _planRepository.GetPlanById(id);
        if (plan is null)
        {
            TempData["ErrorMessage"] = "Plan not found.";
            return RedirectToAction(nameof(Index));
        }

        if (plan.IsActive == false)
        {
            TempData["ErrorMessage"] = "Plan is not active.";
            return RedirectToAction(nameof(Index));
        }


        var hasMemberships =
            await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, cancellationToken);
        if (hasMemberships)
        {
            TempData["ErrorMessage"] = "This plan cannot be edited because it has active or upcoming memberships.";
            return RedirectToAction(nameof(Index));
        }

        EditPlanViewModel model = new EditPlanViewModel
        {
            Id = plan.Id,
            Name = plan.Name,
            Description = plan.Description,
            DurationDays = plan.DurationDays,
            Price = plan.Price
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(EditPlanViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var plan = await _planRepository.GetPlanById(model.Id);

        if (plan is null)
        {
            TempData["ErrorMessage"] = "Plan not found.";
            return RedirectToAction(nameof(Edit));
        }

        if (plan.IsActive == false)
        {
            TempData["ErrorMessage"] = "Plan is not active.";
            return RedirectToAction(nameof(Edit));
        }

        var hasMemberships =
            await _membershipRepository.AnyAsync(m => m.PlanId == model.Id && m.EndDate > DateTime.Now);
        if (hasMemberships)
        {
            TempData["ErrorMessage"] = "This plan cannot be edited because it has active or upcoming memberships.";
            return RedirectToAction(nameof(Edit));
        }

        plan.Price = model.Price;
        plan.DurationDays = model.DurationDays;
        plan.Description = model.Description ?? plan.Description;

        var result = await _planRepository.UpdateAsync();

        if (result == 0)
        {
            TempData["ErrorMessage"] = "Failed to update the plan.";
            return RedirectToAction(nameof(Edit));
        }

        TempData["SuccessMessage"] = "Plan updated successfully.";
        return RedirectToAction(nameof(Index));
    }
}