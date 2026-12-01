using GymManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers;

public class MemberController : Controller
{
    private readonly IMemberService _memberService;

    public MemberController(IMemberService memberService)
    {
        _memberService = memberService;
    }
    public async Task<IActionResult> Index(CancellationToken token)
    {
        var members = await _memberService.GetAllMembersAsync(token);
        return View(members);
    }

    public async Task<IActionResult> Details([FromRoute]int id, CancellationToken token)
    {
        var member = await _memberService.GetMemberDetailsAsync(id, token);
        if (member is null)
        {
            TempData["ErrorMessage"] = "Member not found.";
            return RedirectToAction(nameof(Index));
        }
        return View(member);
    }
}