using System.Linq.Expressions;
using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Interfaces;

public interface IMembershipRepository : IGenericRepository<Membership>
{
    Task<List<Membership>> GetAllMembershipsWithMemberAndPlans(Expression<Func<Membership, bool>>? predicate = null,
        CancellationToken token = default);
    Task<DateTime?> GetLastMembershipEndDateForMemberAsync(int memberId, CancellationToken token = default);
}