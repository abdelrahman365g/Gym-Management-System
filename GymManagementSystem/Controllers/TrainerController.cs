using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Trainers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers;

[Authorize(Roles = "SuperAdmin")]
public class TrainerController : Controller
{
    private readonly ITrainerService _trainerService;

    public TrainerController(ITrainerService trainerService)
    {
        _trainerService = trainerService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken token = default)
    {
        var trainers = await _trainerService.GetAllTrainersAsync(token);
        return View(trainers);
    }

    [HttpGet]
    public async Task<IActionResult> Details([FromRoute] int id, CancellationToken token)
    {
        var trainer = await _trainerService.GetTrainerDetailsAsync(id, token);
        if (trainer is null)
        {
            TempData["ErrorMessage"] = "Trainer not found.";
            return RedirectToAction(nameof(Index));
        }

        return View(trainer);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken token)
    {
        if (!ModelState.IsValid) return View(model);
        bool result = await _trainerService.CreateTrainerAsync(model, token);
        if (!result)
        {
            TempData["ErrorMessage"] =
                "Trainer with this email or phone number already exists or trainer is not old enough.";
            return View(model);
        }

        TempData["SuccessMessage"] = "Trainer created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken token)
    {
        var trainer = await _trainerService.GetTrainerToUpdateAsync(id, token);
        if (trainer is null)
        {
            TempData["ErrorMessage"] = "Trainer not found.";
            return RedirectToAction(nameof(Index));
        }

        return View(trainer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, UpdateTrainerViewModel model, CancellationToken token)
    {
        if (!ModelState.IsValid) return View(model);
        bool result = await _trainerService.UpdateTrainerAsync(id, model, token);
        if (!result)
        {
            TempData["ErrorMessage"] = "Failed to update trainer.";
            return View(model);
        }

        TempData["SuccessMessage"] = "Trainer updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var trainer = await _trainerService.GetTrainerDetailsAsync(id);
        if (trainer is null)
        {
            TempData["ErrorMessage"] = "Trainer not found.";
            return RedirectToAction(nameof(Index));
        }

        return View(trainer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken token)
    {
        bool result = await _trainerService.DeleteTrainerAsync(id, token);
        if (!result)
            TempData["ErrorMessage"] = "Failed to delete trainer.";
        else
            TempData["SuccessMessage"] = "Trainer deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}