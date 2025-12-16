using Wahaj_Educational_App.Entites.Quiz;

namespace Wahaj_Educational_App.Interface;

public interface IQuizRepository
{
    Task<Quiz?> GetQuizByIdWithQuestionsAsync(Guid id);
    Task<Quiz> CreateQuizAsync(Quiz quiz);
    Task<StudentQuizResult> SaveResultAsync(StudentQuizResult result);
    Task<List<StudentQuizResult>> GetUserResultsAsync(Guid userId);
}