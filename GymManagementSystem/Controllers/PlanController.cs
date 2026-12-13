using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Plans;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers;

[Authorize]
public class PlanController : Controller
{
    private readonly IPlanService _planService;

    public PlanController(IPlanService planService)
    {
        _planService = planService;
    }

    public async Task<IActionResult> Index()
    {
        var plans = await _planService.GetAllPlans();
        return View(plans);
    }

    [HttpGet]
    public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken cancellationToken)
    {
        var plan = await _planService.GetPlanModelAsync(id, cancellationToken);
        if (plan is null)
        {
            TempData["ErrorMessage"] = "Plan Cannot be edited. Plan does not exist or has active memberships.";
            return RedirectToAction(nameof(Index));
        }

        return View(plan);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel model, CancellationToken token)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _planService.UpdatePlanAsync(id, model, token);

        if (!result)
        {
            TempData["ErrorMessage"] = "Failed to update the plan.";
            return RedirectToAction(nameof(Edit));
        }

        TempData["SuccessMessage"] = "Plan updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id, CancellationToken token)
    {
        var result = await _planService.ToggleActivationStatusAsync(id, token);

        if (!result)
            TempData["ErrorMessage"] = "Failed to update plan status.";
        else
            TempData["SuccessMessage"] = "Plan status updated successfully.";
        
        return RedirectToAction(nameof(Index));
    }
}