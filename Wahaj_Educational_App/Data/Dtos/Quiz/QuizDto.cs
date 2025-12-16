namespace Wahaj_Educational_App.Data.Dtos.Quiz;

public class QuizDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int DurationInMinutes { get; set; }
    public int QuestionsCount { get; set; }
}