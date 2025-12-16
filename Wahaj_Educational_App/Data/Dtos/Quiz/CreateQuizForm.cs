using System.ComponentModel.DataAnnotations;

namespace Wahaj_Educational_App.Data.Dtos.Quiz;

public class CreateQuizForm
{
    [Required]
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DurationInMinutes { get; set; }
    public Guid LessonId { get; set; }
    public List<CreateQuestionDto> Questions { get; set; } = new();
}