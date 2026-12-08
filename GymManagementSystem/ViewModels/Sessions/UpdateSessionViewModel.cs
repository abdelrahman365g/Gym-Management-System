using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Sessions;

public class UpdateSessionViewModel
{
    [Required(ErrorMessage = "Description is required")]
    [StringLength(500, MinimumLength = 2, ErrorMessage = "Description must be between 2 and 500 characters")]
    public string Description { get; set; } = null!;

    [Range(1, int.MaxValue, ErrorMessage = "Please choose a trainer")]
    [Display(Name = "Trainer")]
    public int TrainerId { get; set; }

    [Required(ErrorMessage = "Start date is required")]
    [Display(Name = "Start Date")]
    public DateTime StartDate { get; set; }

    [Required(ErrorMessage = "End date is required")]
    [Display(Name = "End Date")]
    public DateTime EndDate { get; set; }
}
