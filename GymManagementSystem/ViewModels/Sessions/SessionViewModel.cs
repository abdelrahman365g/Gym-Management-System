namespace GymManagementSystem.ViewModels.Sessions;

public class SessionViewModel
{
    public int Id { get; set; }
    public string Description { get; set; } = null!;
    public string TrainerName { get; set; } = null!;
    public int Capacity { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status => EndDate < DateTime.Now ? "Completed" : StartDate > DateTime.Now ? "Upcoming" : "Ongoing";
    public TimeSpan Duration => EndDate - StartDate;
    public string TimeRangeDisplay => $"{StartDate:hh:mm tt} - {EndDate:hh:mm tt}";
}
