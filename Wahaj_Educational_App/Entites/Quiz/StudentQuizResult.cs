using System.ComponentModel.DataAnnotations;

namespace Wahaj_Educational_App.Entites.Quiz;

public class StudentQuizResult
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    
    public AppUser? User { get; set; }

   
    public Quiz? Quiz { get; set; }

    public int ScoreAchieved { get; set; }
    public int TotalScore { get; set; } 
    public bool IsPassed { get; set; }
    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
}