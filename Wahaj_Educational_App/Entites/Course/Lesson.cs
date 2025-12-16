using System.ComponentModel.DataAnnotations;

namespace Wahaj_Educational_App.Entites;

public class Lesson
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(255)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string VideoUrl { get; set; } = string.Empty;

    public TimeSpan Duration { get; set; }

    public int LessonOrder { get; set; }

 
    public Guid CourseId { get; set; }
    public Course? Course { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}