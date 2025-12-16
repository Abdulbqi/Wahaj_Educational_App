using System.ComponentModel.DataAnnotations;
using Wahaj_Educational_App.Entites;
using Wahaj_Educational_App.Helpers;

namespace Wahaj_Educational_App.Data.Dtos.User;

public class CreateAdminForm
{
    [Required]
    [MinLength(8,ErrorMessage = "Password must be at least 8 characters long.")]
    public string?Password{ get; set; }
    [Required]
    [IraqPhoneNumber]
    public string? PhoneNumber { get; set; }
    [Required]
    [MinLength(2, ErrorMessage = "Full Name must be at least 2 characters long.")]
    public string? FullName { get; set; }
    [Required]
    [EmailAddress(ErrorMessage = "Invalid Email Address.")]
    public string? Email { get; set; }
    public UserRole? UserRole { get; set; } 
}