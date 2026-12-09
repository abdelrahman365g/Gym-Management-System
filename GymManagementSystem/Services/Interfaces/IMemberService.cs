using GymManagementSystem.ViewModels.Members;

namespace GymManagementSystem.Services.Interfaces;

public interface IMemberService
{
    Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken token = default);
    Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken token = default);
    Task<bool> CreateMemberAsync(CreateMemberViewModel member, CancellationToken token = default);
    Task<UpdateMemberViewModel?> GetMemberAsync(int memberId, CancellationToken token = default);
    Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken token = default);
    Task<bool> DeleteMemberAsync(int id, CancellationToken token = default);
    Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken token = default);
    Task<bool> DeleteMemberPhotoAsync(int memberId, CancellationToken token = default);
}