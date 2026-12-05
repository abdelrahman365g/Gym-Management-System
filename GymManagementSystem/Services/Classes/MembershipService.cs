using AutoMapper;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Memberships;

namespace GymManagementSystem.Services.Classes;

public class MembershipService: IMembershipService
{
    private readonly IMembershipRepository _membershipRepository;
    private readonly IMapper _mapper;

    public MembershipService(IMembershipRepository membershipRepository, IMapper mapper)
    {
        _membershipRepository = membershipRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken cancellationToken = default)
    {
        var memberships = await _membershipRepository.GetAllMembershipsWithMemberAndPlans(token: cancellationToken);
        return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
    }
}