using Wahaj_Educational_App.Entites.Quiz;

namespace Wahaj_Educational_App.Data.Dtos.Quiz;

public class StudentAnswerDto
{
    public Guid QuestionId { get; set; }
    public CorrectAnswer SelectedAnswer { get; set; } 
}