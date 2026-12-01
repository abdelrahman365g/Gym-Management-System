using AutoMapper;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Members;

namespace GymManagementSystem.Services.Classes;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _memberRepository;
    private readonly IMapper _mapper;

    public MemberService(IMemberRepository memberRepository, IMapper mapper)
    {
        _memberRepository = memberRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken token = default)
    {
        var members = await _memberRepository.GetAllAsync(token);
        var viewModels = _mapper.Map<IEnumerable<MemberViewModel>>(members);
        return viewModels;
    }

    public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken token = default)
    {
        var datetime = DateTime.UtcNow;
        var member = await _memberRepository.GetMemberWithMembership(memberId, datetime, token);

        if (member is null) return null;

        var viewModel = _mapper.Map<MemberDetailsViewModel>(member);
        var membership = member.Memberships.FirstOrDefault();
        if (membership is not null) viewModel.MembershipStatus = membership.Status;
        return viewModel;
    }
}