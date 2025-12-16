using Wahaj_Educational_App.Data.Dtos.User;
using Wahaj_Educational_App.Entites;

namespace Wahaj_Educational_App.Interface;

public interface IUserService
{
    Task<(UserDto? user, string? token, string? error)> Login(LoginForm loginForm);
    Task<(AppUser? user, string? error)> DeleteUser(Guid id);
    Task<(UserDto? UserDto, string? error)> Register(RegisterForm registerForm);
    Task<(object? T,string?error)> VerifyAccount(VerifyAccountForm verifyAccountForm);
    Task <(object? T,string?error)> ResendOtp(ResendOtpForm resendOtpForm);
    Task<(AppUser? user, string? error)> UpdateUser(UpdateUserForm updateUserForm, Guid id);

    Task<(UserDto? user, string? error)> GetUserById(Guid id);
    Task<(UserDto? UserDto, string? error)> CreateAdmin(CreateAdminForm createAdminForm);
    
    Task<(UserDto? user, string? error)> GetMyProfile(Guid id);
}