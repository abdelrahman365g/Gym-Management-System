using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Plans;

public class UpdatePlanViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Price is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Duration is required")]
    [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days.")]
    [Display(Name = "Duration")]
    public int DurationDays { get; set; }

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    public string? Description { get; set; } = null!;
}