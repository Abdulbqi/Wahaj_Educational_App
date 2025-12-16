using System.ComponentModel.DataAnnotations;
using Wahaj_Educational_App.Helpers;

namespace Wahaj_Educational_App.Data.Dtos.User;

public class UpdateUserForm
{
    [IraqPhoneNumber]
    public string? PhoneNumber { get; set; }
    [MinLength(2, ErrorMessage = "FullName must be at least 2 characters")]
    public string? FullName { get; set; }
    [EmailAddress(ErrorMessage = "Invalid Email Address.")]
    public string? Email { get; set; }
    
}