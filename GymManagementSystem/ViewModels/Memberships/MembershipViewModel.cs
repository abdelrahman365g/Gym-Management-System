using GymManagementSystem.Entities;

namespace GymManagementSystem.ViewModels.Memberships;

public class MembershipViewModel
{
    public int MemberId { get; set; }
    public string MemberName { get; set; } = null!;
    public string PlanName { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = null!;
    public int RemainingDays => Math.Max(0, (int)Math.Ceiling((EndDate - DateTime.Now).TotalDays));
}