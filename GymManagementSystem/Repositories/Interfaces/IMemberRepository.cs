using System.Linq.Expressions;
using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Interfaces;

public interface IMemberRepository : IGenericRepository<Member>
{
    Task<Member?> GetMemberWithMembership(int id, DateTime dateTime, CancellationToken token = default);
    Task<string?> GetPhotoAsync(int memberId, CancellationToken token = default);
}