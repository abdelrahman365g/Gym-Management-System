using GymManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers;

public class TrainerController : Controller
{
    private readonly ITrainerService _trainerService;

    public TrainerController(ITrainerService trainerService)
    {
        _trainerService = trainerService;
    }

    public async Task<IActionResult> Index(CancellationToken token = default)
    {
        var trainers = await _trainerService.GetAllTrainersAsync(token);
        return View(trainers);
    }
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
}