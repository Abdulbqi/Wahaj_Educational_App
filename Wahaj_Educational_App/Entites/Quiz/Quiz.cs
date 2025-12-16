using System.ComponentModel.DataAnnotations;
namespace Wahaj_Educational_App.Entites.Quiz;

public class Quiz
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [Required]
    [MaxLength(255)]
    public string Title { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    public int DurationInMinutes { get; set; }
    public Lesson? Lesson { get; set; }
    
    public ICollection<Question>? Questions { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    
}   