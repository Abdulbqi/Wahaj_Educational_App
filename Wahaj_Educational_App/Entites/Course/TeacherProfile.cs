using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Wahaj_Educational_App.Entites;

public class TeacherProfile
{
    [Key]
    [ForeignKey("User")]
    public Guid TeacherId { get; set; } 

    public AppUser? User { get; set; } 


    [Required]
    public string Biography { get; set; } = string.Empty; 

    [MaxLength(100)]
    public string? Specialty { get; set; } 

    [Column(TypeName = "decimal(3, 2)")]
    public decimal Rating { get; set; } = 0.0m; 

    public ICollection<Course>? CoursesTaught { get; set; }
}