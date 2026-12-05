using GymManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers;

public class MembershipController : Controller
{
    private readonly IMembershipService _membershipService;

    public MembershipController(IMembershipService membershipService)
    {
        _membershipService = membershipService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken token)
    {
        var memberships = await _membershipService.GetAllMembershipsAsync(token);
        return View(memberships);
    }
}