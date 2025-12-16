using Wahaj_Educational_App.Entites.Quiz;

namespace Wahaj_Educational_App.Data.Dtos.Quiz;

public class CreateQuestionDto
{
    public string Text { get; set; } = string.Empty;
    public string OptionA { get; set; } = string.Empty;
    public string OptionB { get; set; } = string.Empty;
    public string OptionC { get; set; } = string.Empty;
    public string OptionD { get; set; } = string.Empty;
    public CorrectAnswer  CorrectAnswer { get; set; } = CorrectAnswer.A;
    public int Points { get; set; } = 1;
}