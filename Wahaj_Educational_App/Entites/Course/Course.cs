using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Wahaj_Educational_App.Entites;

public class Course
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(255)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Column(TypeName = "decimal(18, 2)")] 
    public decimal Price { get; set; }
    
    public string? CoverImageUrl { get; set; } 

  
    public Guid TeacherId { get; set; }
    public AppUser? Teacher { get; set; } 


    public Guid CategoryId { get; set; }
    public CourseGategory? Category { get; set; }


    public ICollection<Lesson>? Lessons { get; set; }
    public ICollection<UserEnrollment>? Enrollments { get; set; } // المشتركون

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}