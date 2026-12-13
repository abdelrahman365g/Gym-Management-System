using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using GymManagementSystem.Models;
using GymManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace GymManagementSystem.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly IAnalyticsService _analyticsService;

    public HomeController(IAnalyticsService analyticsService)
    {
        _analyticsService = analyticsService;
    }

    public async Task<IActionResult> Index(CancellationToken token)
    {
        return View(await _analyticsService.GetAnalyticsAsync(token));
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}