using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Members;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers;

[Authorize(Roles = "SuperAdmin")]
public class MemberController : Controller
{
    private readonly IMemberService _memberService;
    private readonly IAttachmentService _attachmentService;

    public MemberController(IMemberService memberService, IAttachmentService attachmentService)
    {
        _memberService = memberService;
        _attachmentService = attachmentService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken token)
    {
        var members = await _memberService.GetAllMembersAsync(token);
        return View(members);
    }

    [HttpGet]
    public async Task<IActionResult> Details([FromRoute] int id, CancellationToken token)
    {
        var member = await _memberService.GetMemberDetailsAsync(id, token);
        if (member is null)
        {
            TempData["ErrorMessage"] = "Member not found.";
            return RedirectToAction(nameof(Index));
        }

        return View(member);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken token)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _memberService.CreateMemberAsync(model, token);
        if (!result)
        {
            ModelState.AddModelError(string.Empty,
                "Member with this email or phone number already exists or member is not old enough.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Member created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken token)
    {
        var member = await _memberService.GetMemberAsync(id, token);
        if (member is null)
        {
            TempData["ErrorMessage"] = "Member not found.";
            return RedirectToAction(nameof(Index));
        }

        return View(member);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, UpdateMemberViewModel model, CancellationToken token)
    {
        if (!ModelState.IsValid)
        {
            model.PhotoUrl = await _memberService.GetMemberPhotoAsync(id, token);
            return View(model);
        }
        var result = await _memberService.UpdateMemberAsync(id, model, token);
        if (!result)
        {
            model.PhotoUrl = await _memberService.GetMemberPhotoAsync(id, token);
            ModelState.AddModelError(string.Empty, "Failed to update member.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Member updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken token)
    {
        var member = await _memberService.GetMemberDetailsAsync(id, token);
        if (member is null)
        {
            TempData["ErrorMessage"] = "Member not found.";
            return RedirectToAction(nameof(Index));
        }

        return View(member);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirm(int id, CancellationToken token)
    {
        var result = await _memberService.DeleteMemberAsync(id, token);
        if (!result)
            TempData["ErrorMessage"] = "Cannot delete member.";
        else
            TempData["SuccessMessage"] = "Member deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Picture(int id, CancellationToken token)
    {
        var photo = await _memberService.GetMemberPhotoAsync(id, token);
        if (string.IsNullOrEmpty(photo))
            return NotFound();

        var file = _attachmentService.GetFile(photo, "MembersPictures");
        if (file is null)
            return NotFound();

        return File(file.Value.stream, file.Value.contentType);
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePicture([FromRoute] int id, CancellationToken token)
    {
        bool result = await _memberService.DeleteMemberPhotoAsync(id, token);
        if (result)
            TempData["SuccessMessage"] = "Profile photo removed.";
        else
            TempData["ErrorMessage"] = "Failed to remove profile photo.";

        return RedirectToAction(nameof(Edit), new { id });
    }
}