using GymManagementSystem.ViewModels.Memberships;

namespace GymManagementSystem.Services.Interfaces;

public interface IMembershipService
{
    Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropdownAsync(CancellationToken token = default);
    Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropdownAsync(CancellationToken token = default);
    Task<bool> CreateMembershipAsync(CreateMemberShipViewModel model, CancellationToken token = default);
    Task<bool> CancelMembershipAsync(int id, CancellationToken token = default);
}