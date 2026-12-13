using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Sessions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Controllers;

[Authorize]
public class SessionController : Controller
{
    private readonly ISessionService _sessionService;

    public SessionController(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken token)
    {
        var sessions = await _sessionService.GetAllSessionsAsync(token);
        return View(sessions);
    }

    [HttpGet]
    public async Task<IActionResult> Details([FromRoute] int id, CancellationToken token)
    {
        var session = await _sessionService.GetSessionDetailsAsync(id, token);
        if (session is null)
        {
            TempData["ErrorMessage"] = "Session not found.";
            return RedirectToAction(nameof(Index));
        }

        return View(session);
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken token)
    {
        await PopulateDropdown(token);

        DateTime startDate = DateTime.Today.AddDays(1).AddHours(9);
        return View(new CreateSessionViewModel
        {
            StartDate = startDate,
            EndDate = startDate.AddHours(1)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken token)
    {
        if (!ModelState.IsValid)
        {
            await PopulateDropdown(token);
            return View(model);
        }

        bool result = await _sessionService.CreateSessionAsync(model, token);
        if (!result)
        {
            ModelState.AddModelError(string.Empty,
                "Failed to schedule session. Start must be in the future, end must be after start, and the trainer must be free at that time.");
            await PopulateDropdown(token);
            return View(model);
        }

        TempData["SuccessMessage"] = "Session scheduled successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken token)
    {
        var session = await _sessionService.GetSessionToUpdateAsync(id, token);
        if (session is null)
        {
            TempData["ErrorMessage"] = "Session cannot be edited. It does not exist or is not upcoming.";
            return RedirectToAction(nameof(Index));
        }

        await PopulateDropdown(token);
        return View(session);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, UpdateSessionViewModel model, CancellationToken token)
    {
        if (!ModelState.IsValid)
        {
            await PopulateDropdown(token);
            return View(model);
        }

        bool result = await _sessionService.UpdateSessionAsync(id, model, token);
        if (!result)
        {
            ModelState.AddModelError(string.Empty,
                "Failed to update session. It must be upcoming, end must be after start, and the trainer must be free at that time.");
            await PopulateDropdown(token);
            return View(model);
        }

        TempData["SuccessMessage"] = "Session updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken token)
    {
        var session = await _sessionService.GetSessionDetailsAsync(id, token);
        if (session is null || session.Status == "Ongoing")
        {
            TempData["ErrorMessage"] = "Session cannot be deleted. It does not exist or is ongoing.";
            return RedirectToAction(nameof(Index));
        }

        return View(session);
    }

    // No [ActionName("Delete")] here: Delete.cshtml posts to "DeleteConfirmed"
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken token)
    {
        bool result = await _sessionService.DeleteSessionAsync(id, token);
        if (!result)
            TempData["ErrorMessage"] = "Failed to delete session.";
        else
            TempData["SuccessMessage"] = "Session deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDropdown(CancellationToken token)
    {
        ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForDropdownAsync(token), "Id", "Name");
    }
}
