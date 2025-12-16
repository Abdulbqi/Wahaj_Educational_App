namespace Wahaj_Educational_App.Data.Dtos.Quiz;

public class QuizResultDto
{
    public Guid QuizId { get; set; }
    public int ScoreAchieved { get; set; }
    public int TotalScore { get; set; }
    public string Message { get; set; } = string.Empty;
    public bool IsPassed { get; set; }
}