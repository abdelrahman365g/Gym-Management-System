using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Account;

public class ResetPasswordViewModel
{
    public string Email { get; set; } = null!;
    public string Token { get; set; } = null!;

    [Required(ErrorMessage = "New Password is required.")]
    [DataType(DataType.Password)]
    [Display(Name = "New Password")]
    public string NewPassword { get; set; } = null!;
    
    [Required(ErrorMessage = "New Password is required.")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirm Password")]
    [Compare("NewPassword", ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = null!;
     
}