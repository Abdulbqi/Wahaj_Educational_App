namespace Wahaj_Educational_App.Data.Dtos.Quiz;

public class QuestionDto
{
    public Guid Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public List<string> Options { get; set; } = new List<string>();
}