using System.ComponentModel.DataAnnotations;
using Wahaj_Educational_App.Helpers;

namespace Wahaj_Educational_App.Data.Dtos.User;

public class ResendOtpForm
{
    [Required]
    [IraqPhoneNumber]
    public string PhoneNumber { get; set; } = string.Empty;
    
    public OtpType OtpType { get; set; } = OtpType.Registration;
}

public enum OtpType
{
    Registration = 0,
    PasswordReset = 1
}