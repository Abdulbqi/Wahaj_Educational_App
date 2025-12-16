using Wahaj_Educational_App.Entites;

namespace Wahaj_Educational_App.Data.Dtos.User;

public class TokenDTO
{
    public Guid? id { get; set; }
    public string? Name { get; set; }
    public UserRole Role { get; set; }
}