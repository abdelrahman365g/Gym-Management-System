using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Account;

public class ForgetPasswordViewModel
{
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Enter a valid email address")]
    public string Email { get; set; } = null!;
}