using Wahaj_Educational_App.Entites;

namespace Wahaj_Educational_App.Data.Dtos.User;

public class UserDto :BaseDto<Guid>
{
    public Guid Id { get; set; }
    public string FullName { get; set; }
        
    public string? PhoneNumber { get; set; }
    public UserRole? Role { get; set; }
    public string Token { get; set; }

}