using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wahaj_Educational_App.Data.Dtos.User;
using Wahaj_Educational_App.Interface;

namespace Wahaj_Educational_App.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet("GetById{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var (user, error) = await _userService.GetUserById(id);
        
        if (error != null)
            return NotFound(new { error });

        return Ok(user);
    }

    [HttpPut("UpdateUser{id}")]
    public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserForm updateUserForm)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        
        var userIdClaim = User.FindFirst("id")?.Value;
        var isAdmin = User.FindFirst("isAdmin")?.Value == "1";

        if (!isAdmin && (!Guid.TryParse(userIdClaim, out var currentUserId) || currentUserId != id))
            return Forbid();

        var (user, error) = await _userService.UpdateUser(updateUserForm, id);
        
        if (error != null)
            return BadRequest(new { error });

        return Ok(new { message = "User updated successfully", user });
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("DeleteUser{id}")]
    public async Task<IActionResult> DeleteUser(Guid id)
    {
        var (user, error) = await _userService.DeleteUser(id);
        
        if (error != null)
            return NotFound(new { error });

        return Ok(new { message = "User deleted successfully", user });
    }
}