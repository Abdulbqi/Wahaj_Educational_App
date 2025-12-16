using Microsoft.EntityFrameworkCore;
using Wahaj_Educational_App.Entites;
using Wahaj_Educational_App.Entites.Quiz;

namespace Wahaj_Educational_App.Data;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options)
    {
    }
    public DbSet<AppUser> Users { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<Lesson> Lessons { get; set; }
    public DbSet<CourseGategory> Categories { get; set; }
    public DbSet<UserEnrollment> UserEnrollments { get; set; }


    public DbSet<TeacherProfile> TeacherProfiles { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Course>()
            .HasOne(c => c.Teacher) 
            .WithMany(u => u.CoursesTaught)
            .HasForeignKey(c => c.TeacherId)
            .OnDelete(DeleteBehavior.Restrict); 
        
        modelBuilder.Entity<UserEnrollment>()
            .HasOne(ue => ue.User)
            .WithMany(u => u.Enrollments) 
            .HasForeignKey(ue => ue.UserId)
            .OnDelete(DeleteBehavior.Cascade); 

        modelBuilder.Entity<UserEnrollment>()
            .HasOne(ue => ue.Course) 
            .WithMany(c => c.Enrollments)
            .HasForeignKey(ue => ue.CourseId)
            .OnDelete(DeleteBehavior.Cascade); 

       
        modelBuilder.Entity<UserEnrollment>()
            .HasIndex(ue => new { ue.UserId, ue.CourseId })
            .IsUnique(); 
        
        modelBuilder.Entity<TeacherProfile>()
            .HasOne(tp => tp.User) 
            .WithOne()
            .HasForeignKey<TeacherProfile>(tp => tp.User.Id)
            .IsRequired();
    }
    public DbSet<Quiz> Quizzes { get; set; }
    public DbSet<Question> Questions { get; set; }
    public DbSet<StudentQuizResult> QuizResults { get; set; }
}