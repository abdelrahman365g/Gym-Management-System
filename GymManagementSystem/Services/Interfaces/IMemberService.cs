using GymManagementSystem.ViewModels.Members;

namespace GymManagementSystem.Services.Interfaces;

public interface IMemberService
{
    Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken token = default);
    Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken token = default);
}