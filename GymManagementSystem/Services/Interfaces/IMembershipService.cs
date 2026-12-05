using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.Memberships;

namespace GymManagementSystem.Services.Interfaces;

public interface IMembershipService
{
    Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken cancellationToken = default);
}