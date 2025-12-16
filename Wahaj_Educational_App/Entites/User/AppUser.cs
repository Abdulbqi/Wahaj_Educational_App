using System.ComponentModel.DataAnnotations;

namespace Wahaj_Educational_App.Entites;

public class AppUser
{
    [Key] public Guid Id { get; set; }

    [Required] [MaxLength(100)] public string? FullName { get; set; }

    [EmailAddress] [MaxLength(100)] public string? Email { get; set; }

    [Required] [MaxLength(11)] public string? PhoneNumber { get; set; }

    [Required] public string? Password { get; set; }

    public UserRole? Role { get; set; } = UserRole.Student;

    public bool? isVerified { get; set; } = false;

    public bool? isActive { get; set; } = true;

    public bool? isDeleted { get; set; } = false;

    [MaxLength(10)] public string? Otp { get; set; }

    public DateTime? OtpExpiry { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
    public ICollection<Course>? CoursesTaught { get; set; }
    public ICollection<UserEnrollment>? Enrollments { get; set; }

}

public enum UserRole
{
    Student = 0,
    Admin = 1,
    Teacher = 2 
}