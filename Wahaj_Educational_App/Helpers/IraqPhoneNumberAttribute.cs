using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Wahaj_Educational_App.Helpers;

public class IraqPhoneNumberAttribute :ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null) return ValidationResult.Success;

        string phone = value.ToString()!.Trim();

        if (!Regex.IsMatch(phone, @"^\+?\d+$"))
            return new ValidationResult("رقم الهاتف يجب أن يحتوي على أرقام فقط (مع رمز + اختياري).");

        // Must start with +964 or 07
        if (!(phone.StartsWith("+964") || phone.StartsWith("07")))
            return new ValidationResult("رقم الهاتف يجب أن يبدأ بـ +964 أو 07.");

        // Handle +964 case
        if (phone.StartsWith("+964"))
        {
            if (phone.Length != 14) // +964 + 10 digits
                return new ValidationResult("رقم الهاتف مع +964 يجب أن يتكون من 13 خانة.");
        }

        // Handle 07 case
        if (phone.StartsWith("07"))
        {
            if (phone.Length != 11) // 07 + 9 digits
                return new ValidationResult("رقم الهاتف  يجب أن يتكون من 11 خانة.");
        }

        return ValidationResult.Success;
    }
}

