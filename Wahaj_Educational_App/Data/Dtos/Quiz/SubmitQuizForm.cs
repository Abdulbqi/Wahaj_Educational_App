namespace Wahaj_Educational_App.Data.Dtos.Quiz;

public class SubmitQuizForm
{
    public Guid QuizId { get; set; }
    public List<StudentAnswerDto> Answers { get; set; } = new();
}