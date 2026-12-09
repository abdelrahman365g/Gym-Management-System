using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Members;

public class UpdateMemberViewModel
{
    public int Id { get; set; }
    [DisplayName("Photo File")] public IFormFile? PhotoFile { get; set; }
    public string? PhotoUrl { get; set; }
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid Email Format")]
    [StringLength(100, ErrorMessage = "Email must not exceed 100 characters")]
    [DataType(DataType.EmailAddress)]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Phone Number is required")]
    [RegularExpression(@"^(010|011|012|015)\d{8}", ErrorMessage = "Please Enter a valid Egyptian Phone Number")]
    [DataType(DataType.PhoneNumber)]
    public string Phone { get; set; } = null!;

    [Required(ErrorMessage = "Building Number is required")]
    [Range(1, 9000, ErrorMessage = "Building Number can only be between 1 and 9000")]
    [DisplayName("Building No.")]
    public int BuildingNumber { get; set; }

    [Required(ErrorMessage = "City is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "City must be between 2 and 100 characters")]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contain letters and spaces")]
    public string City { get; set; } = null!;

    [Required(ErrorMessage = "Street is required")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 150 characters")]
    [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Street can only contain letters, numbers and spaces")]
    public string Street { get; set; } = null!;
}