using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wahaj_Educational_App.Data.Dtos.User;
using Wahaj_Educational_App.Interface;

namespace Wahaj_Educational_App.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;

    public AuthController(IUserService userService)
    {
        _userService = userService;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterForm registerForm)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (user, error) = await _userService.Register(registerForm);
        
        if (error != null)
            return BadRequest(new { error });

        return Ok(new 
        { 
            message = "Registration successful. Please verify your account with OTP.",
            user 
        });
    }

    [AllowAnonymous]
    [HttpPost("verify")]
    public async Task<IActionResult> VerifyAccount([FromBody] VerifyAccountForm verifyAccountForm)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (result, error) = await _userService.VerifyAccount(verifyAccountForm);
        
        if (error != null)
            return BadRequest(new { error });

        return Ok(result);
    }

    [AllowAnonymous]
    [HttpPost("resend-otp")]
    public async Task<IActionResult> ResendOtp([FromBody] ResendOtpForm resendOtpForm)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (result, error) = await _userService.ResendOtp(resendOtpForm);
        
        if (error != null)
            return BadRequest(new { error });

        return Ok(result);
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginForm loginForm)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (user, token, error) = await _userService.Login(loginForm);
        
        if (error != null)
            return BadRequest(new { error });

        return Ok(new { user, token });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("create-admin")]
    public async Task<IActionResult> CreateAdmin([FromBody] CreateAdminForm createAdminForm)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (user, error) = await _userService.CreateAdmin(createAdminForm);
        
        if (error != null)
            return BadRequest(new { error });

        return Ok(new { message = "Admin created successfully", user });
    }

    [Authorize]
    [HttpGet("my-profile")]
    public async Task<IActionResult> GetMyProfile()
    {
        var userIdClaim = User.FindFirst("id")?.Value;
        
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized(new { error = "Invalid token" });

        var (user, error) = await _userService.GetMyProfile(userId);
        
        if (error != null)
            return NotFound(new { error });

        return Ok(user);
    }
}