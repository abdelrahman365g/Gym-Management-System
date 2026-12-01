using System.Linq.Expressions;
using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Interfaces;

public interface IMemberRepository
{
    Task<IEnumerable<Member>> GetAllAsync(CancellationToken token = default);

    Task<Member?> FirstOrDefault(Expression<Func<Member, bool>> predicate, bool tracking = false,
        CancellationToken token = default);

    Task<Member?> GetMemberWithMembership(int id, DateTime dateTime, CancellationToken token = default);
}