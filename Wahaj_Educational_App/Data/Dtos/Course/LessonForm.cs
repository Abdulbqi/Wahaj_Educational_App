namespace Wahaj_Educational_App.Data.Dtos.Lesson;

public class LessonForm
{
    public string Title { get; set; } = string.Empty;
    public string Duration { get; set; } = string.Empty; 
    public int LessonOrder { get; set; }
    public string? VideoUrl { get; set; }
}