using AutoMapper;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Memberships;
using GymManagementSystem.Entities;

namespace GymManagementSystem.Services.Classes;

public class MembershipService : IMembershipService
{
    private readonly IMembershipRepository _membershipRepository;
    private readonly IMapper _mapper;
    private readonly IPlanRepository _planRepository;
    private readonly IMemberRepository _memberRepository;

    public MembershipService(IMembershipRepository membershipRepository, IMapper mapper, IPlanRepository planRepository,
        IMemberRepository memberRepository)
    {
        _membershipRepository = membershipRepository;
        _mapper = mapper;
        _planRepository = planRepository;
        _memberRepository = memberRepository;
    }

    public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(
        CancellationToken cancellationToken = default)
    {
        var memberships = await _membershipRepository.GetAllMembershipsWithMemberAndPlans(token: cancellationToken);
        return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
    }

    public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropdownAsync(CancellationToken token = default)
    {
        var plans = await _planRepository.GetAllPlansAsync(p => p.IsActive, token);
        return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
    }

    public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropdownAsync(
        CancellationToken token = default)
    {
        var members = await _memberRepository.GetAllAsync(token);
        return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
    }

    public async Task<bool> CreateMembershipAsync(CreateMemberShipViewModel model, CancellationToken token = default)
    {
        if (!await _memberRepository.AnyAsync(m => m.Id == model.MemberId, token))
            return false;
        var plan = await _planRepository.GetByIdAsync(model.PlanId, false, token);
        if (plan == null || !plan.IsActive)
            return false;

        var now = DateTime.Now;
        var startDate = model.StartDate ?? now;
        if (startDate < now.Date)
            return false;

        var latestEndDate = await _membershipRepository.GetLastMembershipEndDateForMemberAsync(model.MemberId, token);
        if (latestEndDate.HasValue && startDate <= latestEndDate.Value)
            startDate = latestEndDate.Value.AddDays(1);

        var entity = new Membership
        {
            MemberId = model.MemberId,
            PlanId = model.PlanId,
            StartDate = startDate,
            CreatedAt = now,
            UpdatedAt = now,
            EndDate = startDate.AddDays(plan.DurationDays)
        };

        return await _membershipRepository.AddAsync(entity, token) > 0;
    }

    public async Task<bool> CancelMembershipAsync(int id, CancellationToken token = default)
    {
        var now = DateTime.Now;
        var membership =
            await _membershipRepository.FirstOrDefaultAsync(
                m => m.MemberId == id && m.StartDate <= now && m.EndDate >= now, true, token);
        if (membership == null)
            return false;

        int affectedRows;
        if (membership.StartDate > now)
            affectedRows = await _membershipRepository.DeleteAsync(membership, token);
        else
        {
            membership.EndDate = now;
            membership.UpdatedAt = now;
            affectedRows = await _membershipRepository.UpdateAsync(token);
        }

        return affectedRows > 0;
    }
}