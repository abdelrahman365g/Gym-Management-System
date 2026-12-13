using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Memberships;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Controllers;

[Authorize]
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

    [HttpGet]
    public async Task<IActionResult> Create(int? id, CancellationToken token)
    {
        await PopulateDropdown(token);
        return View(new CreateMemberShipViewModel
        {
            MemberId = id ?? 0,
            StartDate = DateTime.Now
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateMemberShipViewModel model, CancellationToken token)
    {
        if (!ModelState.IsValid)
        {
            await PopulateDropdown(token);
            return View(model);
        }

        var result = await _membershipService.CreateMembershipAsync(model, token);
        if (result)
        {
            TempData["SuccessMessage"] = "Membership created successfully.";
            return RedirectToAction("Index");
        }

        TempData["ErrorMessage"] = "Failed to create membership. Please check the input data.";
        await PopulateDropdown(token);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cancel(int id, CancellationToken token)
    {
        var result = _membershipService.CancelMembershipAsync(id, token).Result;
        if (result)
            TempData["SuccessMessage"] = "Membership canceled successfully.";
        else
            TempData["ErrorMessage"] = "Failed to cancel membership.";
        return RedirectToAction("Index");
    }

    private async Task PopulateDropdown(CancellationToken token)
    {
        ViewBag.Members = new SelectList(await _membershipService.GetMembersForDropdownAsync(token), "Id", "Name");
        ViewBag.Plans = new SelectList(await _membershipService.GetPlansForDropdownAsync(token), "Id", "Name");
    }
}