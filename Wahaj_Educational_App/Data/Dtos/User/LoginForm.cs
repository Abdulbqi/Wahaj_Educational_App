using System.ComponentModel.DataAnnotations;
using Wahaj_Educational_App.Helpers;

namespace Wahaj_Educational_App.Data.Dtos.User;

public class LoginForm
{
    [Required]
    [IraqPhoneNumber]
    public string? PhoneNumber { get; set; }
    [Required]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters long.")] 
    public string? Password { get; set; }
}