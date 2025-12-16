using System.ComponentModel.DataAnnotations;

namespace Wahaj_Educational_App.Entites;

public class UserEnrollment
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }
    public AppUser? User { get; set; } 

    public Guid CourseId { get; set; }
    public Course? Course { get; set; } 

    public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true; 
}