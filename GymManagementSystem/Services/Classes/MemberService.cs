using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Members;

namespace GymManagementSystem.Services.Classes;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _memberRepository;
    private readonly IMapper _mapper;
    private readonly IMembershipRepository _membershipRepository;
    private readonly IAttachmentService _attachmentService;
    private const string PhotosFolder = "MembersPictures";

    public MemberService(IMemberRepository memberRepository, IMapper mapper, IMembershipRepository membershipRepository,
        IAttachmentService attachmentService)
    {
        _memberRepository = memberRepository;
        _mapper = mapper;
        _membershipRepository = membershipRepository;
        _attachmentService = attachmentService;
    }

    public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken token = default)
    {
        var members = await _memberRepository.GetAllAsync(token: token);
        var viewModels = _mapper.Map<IEnumerable<MemberViewModel>>(members);
        return viewModels;
    }

    public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken token = default)
    {
        var datetime = DateTime.Now;
        var member = await _memberRepository.GetMemberWithMembership(memberId, datetime, token);

        if (member is null) return null;

        var viewModel = _mapper.Map<MemberDetailsViewModel>(member);
        var membership = member.Memberships.FirstOrDefault();
        if (membership is not null) viewModel.MembershipStatus = membership.Status;
        return viewModel;
    }

    public async Task<bool> CreateMemberAsync(CreateMemberViewModel member, CancellationToken token = default)
    {
        var isOldEnough = member.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
        if (!isOldEnough) return false;

        if (await _memberRepository.AnyAsync(m => m.Email == member.Email, token)) return false;
        if (await _memberRepository.AnyAsync(m => m.Phone == member.Phone, token)) return false;

        await using var photoStream = member.PhotoFile.OpenReadStream();
        var photo = await _attachmentService.UploadAsync(photoStream, member.PhotoFile.FileName, PhotosFolder, token);
        if (string.IsNullOrEmpty(photo)) return false;

        var entity = _mapper.Map<Member>(member);
        entity.Photo = photo;
        var result = await _memberRepository.AddAsync(entity, token);
        return result > 0;
    }

    public async Task<UpdateMemberViewModel?> GetMemberAsync(int memberId, CancellationToken token = default)
    {
        var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, token: token);
        return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
    }

    public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken token = default)
    {
        var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, tracking: true, token: token);
        if (member is null) return false;
        if (await _memberRepository.AnyAsync(m => m.Email == model.Email && m.Id != model.Id, token)) return false;
        if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != model.Id, token)) return false;

        string? photo = "";
        if (model.PhotoFile is not null)
        {
            await using var photoStream = model.PhotoFile.OpenReadStream();
            photo = await _attachmentService.UploadAsync(photoStream, model.PhotoFile.FileName, PhotosFolder, token);
        }

        string? oldPhoto = member.Photo;
        _mapper.Map(model, member);
        if (!string.IsNullOrEmpty(photo))
            member.Photo = photo;
        bool saved = await _memberRepository.UpdateAsync(token) > 0;

        if (saved && !string.IsNullOrEmpty(photo) && !string.IsNullOrEmpty(oldPhoto))
            _attachmentService.Delete(oldPhoto, PhotosFolder);
        else if (!saved && !string.IsNullOrEmpty(photo))
            _attachmentService.Delete(photo, PhotosFolder);

        return saved;
    }

    public async Task<bool> DeleteMemberAsync(int id, CancellationToken token = default)
    {
        var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, tracking: true, token: token);
        if (member is null) return false;

        var dateTimeNow = DateTime.Now;
        var hasActiveMembership =
            await _membershipRepository.AnyAsync(m => m.MemberId == id && m.EndDate > dateTimeNow, token);
        if (hasActiveMembership) return false;

        var result = await _memberRepository.DeleteAsync(member, token) > 0;

        if (result && member.Photo is not null)
        {
            _attachmentService.Delete(member.Photo, PhotosFolder);
        }

        return result;
    }

    public Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken token = default)
    {
        return _memberRepository.GetPhotoAsync(memberId, token);
    }

    public async Task<bool> DeleteMemberPhotoAsync(int memberId, CancellationToken token = default)
    {
        Member? member =
            await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, tracking: true, token: token);
        if (member is null || string.IsNullOrEmpty(member.Photo)) return false;

        string oldPhoto = member.Photo;
        member.Photo = null;
        member.UpdatedAt = DateTime.Now;
        bool saved = await _memberRepository.UpdateAsync(token) > 0;
        if (saved) _attachmentService.Delete(oldPhoto, PhotosFolder);

        return saved;
    }
}