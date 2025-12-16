using Wahaj_Educational_App.Data.Dtos.Quiz;

namespace Wahaj_Educational_App.Interface;

public interface IQuizService
{
    Task<(QuizDto? Quiz, string? Error)> CreateQuizAsync(CreateQuizForm form);
    Task<(List<QuestionDto>? Questions, string? Error)> GetQuizForStudentAsync(Guid quizId);
    Task<(QuizResultDto? Result, string? Error)> SubmitQuizAsync(Guid userId, SubmitQuizForm form);
}