using AutoMapper;
using Wahaj_Educational_App.Data.Dtos.User;
using Wahaj_Educational_App.Entites;
using Wahaj_Educational_App.Helpers;
using Wahaj_Educational_App.Interface;

namespace Wahaj_Educational_App.Services;

public class UserService : IUserService
{
    private readonly IUserRepositroy _repo;
    private readonly JwtTokenGenerator _token;
    private readonly IMapper _mapper;

    public UserService(IUserRepositroy repo, JwtTokenGenerator token, IMapper mapper)
    {
        _repo = repo;
        _token = token;
        _mapper = mapper;
    }

    public async Task<(UserDto? user, string? token, string? error)> Login(LoginForm form)
    {
        try
        {
            var user = await _repo.GetByPhoneAsync(form.PhoneNumber!);
            if (user == null) 
                return (null, null, "User not found");

            if (!user.isVerified.GetValueOrDefault())
                return (null, null, "Account not verified");

            if (!user.isActive.GetValueOrDefault())
                return (null, null, "Account is inactive");

            if (!BCrypt.Net.BCrypt.Verify(form.Password, user.Password))
                return (null, null, "Wrong password");

            var dto = _mapper.Map<UserDto>(user);
            var jwt = _token.GenerateToken(user);
            dto.Token = jwt;

            return (dto, jwt, null);
        }
        catch (Exception ex)
        {
            return (null, null, $"Error: {ex.Message}");
        }
    }

    public async Task<(UserDto? UserDto, string? error)> Register(RegisterForm registerForm)
    {
       
        try
        {
            
            if (await _repo.PhoneExistsAsync(registerForm.PhoneNumber!))
                return (null, "Phone number already registered");

            var user = _mapper.Map<AppUser>(registerForm);
            user.Password = BCrypt.Net.BCrypt.HashPassword(registerForm.Password);
            user.Role = UserRole.Student;
            
            
            var otp = GenerateOTP();
            user.Otp = otp;
            user.OtpExpiry = DateTime.UtcNow.AddMinutes(5);

            await _repo.AddAsync(user);
            

            var dto = _mapper.Map<UserDto>(user);
            return (dto, null);
        }
        catch (Exception ex)
        {
            return (null, $"Error: {ex.Message}");
        }
    }

    public async Task<(object? T, string? error)> VerifyAccount(VerifyAccountForm verifyAccountForm)
    {
        try
        {
            var user = await _repo.GetByPhoneAsync(verifyAccountForm.PhoneNumber!);
            if (user == null)
                return (null, "User not found");

            if (user.isVerified.GetValueOrDefault())
                return (null, "Account already verified");

            if (user.Otp != verifyAccountForm.Otp)
                return (null, "Invalid OTP");

            if (user.OtpExpiry < DateTime.UtcNow)
                return (null, "OTP has expired");

            user.isVerified = true;
            user.isActive = true;
            user.Otp = null;
            user.OtpExpiry = null;

            await _repo.UpdateAsync(user);

            var dto = _mapper.Map<UserDto>(user);
            var token = _token.GenerateToken(user);
            dto.Token = token;

            return (new { user = dto, token }, null);
        }
        catch (Exception ex)
        {
            return (null, $"Error: {ex.Message}");
        }
    }

    public async Task<(object? T, string? error)> ResendOtp(ResendOtpForm resendOtpForm)
    {
        try
        {
            var user = await _repo.GetByPhoneAsync(resendOtpForm.PhoneNumber);
            if (user == null)
                return (null, "User not found");

            if (user.isVerified.GetValueOrDefault() && resendOtpForm.OtpType == OtpType.Registration)
                return (null, "Account already verified");

            var otp = GenerateOTP();
            user.Otp = otp;
            user.OtpExpiry = DateTime.UtcNow.AddMinutes(5);

            await _repo.UpdateAsync(user);
            

            return (new { message = "OTP sent successfully" }, null);
        }
        catch (Exception ex)
        {
            return (null, $"Error: {ex.Message}");
        }
    }

    public async Task<(UserDto? UserDto, string? error)> CreateAdmin(CreateAdminForm createAdminForm)
    {
        try
        {
            if (await _repo.PhoneExistsAsync(createAdminForm.PhoneNumber!))
                return (null, "Phone number already registered");

            if (await _repo.EmailExistsAsync(createAdminForm.Email!))
                return (null, "Email already registered");

            var user = _mapper.Map<AppUser>(createAdminForm);
            user.Password = BCrypt.Net.BCrypt.HashPassword(createAdminForm.Password);
            user.Role = UserRole.Admin;
            user.isVerified = true;
            user.isActive = true;

            await _repo.AddAsync(user);

            var dto = _mapper.Map<UserDto>(user);
            return (dto, null);
        }
        catch (Exception ex)
        {
            return (null, $"Error: {ex.Message}");
        }
    }

    public async Task<(UserDto? user, string? error)> GetUserById(Guid id)
    {
        try
        {
            var user = await _repo.GetByIdAsync(id);
            if (user == null)
                return (null, "User not found");

            var dto = _mapper.Map<UserDto>(user);
            return (dto, null);
        }
        catch (Exception ex)
        {
            return (null, $"Error: {ex.Message}");
        }
    }

    public async Task<(UserDto? user, string? error)> GetMyProfile(Guid id)
    {
        return await GetUserById(id);
    }

    public async Task<(AppUser? user, string? error)> UpdateUser(UpdateUserForm updateUserForm, Guid id)
    {
        try
        {
            var user = await _repo.GetByIdAsync(id);
            if (user == null)
                return (null, "User not found");

            if (!string.IsNullOrEmpty(updateUserForm.PhoneNumber) && 
                updateUserForm.PhoneNumber != user.PhoneNumber)
            {
                if (await _repo.PhoneExistsAsync(updateUserForm.PhoneNumber))
                    return (null, "Phone number already in use");
            }

            if (!string.IsNullOrEmpty(updateUserForm.Email) && 
                updateUserForm.Email != user.Email)
            {
                if (await _repo.EmailExistsAsync(updateUserForm.Email))
                    return (null, "Email already in use");
            }

            _mapper.Map(updateUserForm, user);
            await _repo.UpdateAsync(user);

            return (user, null);
        }
        catch (Exception ex)
        {
            return (null, $"Error: {ex.Message}");
        }
    }

    public async Task<(AppUser? user, string? error)> DeleteUser(Guid id)
    {
        try
        {
            var user = await _repo.GetByIdAsync(id);
            if (user == null)
                return (null, "User not found");

            await _repo.SoftDeleteAsync(id);
            return (user, null);
        }
        catch (Exception ex)
        {
            return (null, $"Error: {ex.Message}");
        }
    }

    private string GenerateOTP()
    {
        Random random = new Random();
        return random.Next(100000, 999999).ToString();
    }
}