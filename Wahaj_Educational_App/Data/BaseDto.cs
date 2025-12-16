using System.ComponentModel.DataAnnotations;
namespace Wahaj_Educational_App.Data;

public class BaseDto<TId>
{
    [Key]public TId Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    
}