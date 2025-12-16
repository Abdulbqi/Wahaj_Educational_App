using Microsoft.EntityFrameworkCore;
using Wahaj_Educational_App.Data;
using Wahaj_Educational_App.Entites.Quiz;

namespace Wahaj_Educational_App.Repositories;

public class QuizRepository
{
    private readonly DataContext _context;

    public QuizRepository(DataContext context)
    {
        _context = context;
    }

    public async Task<Quiz?> GetQuizByIdWithQuestionsAsync(Guid id)
    {
        return await _context.Quizzes // تأكد من إضافة Quizzes في DataContext
            .Include(q => q.Questions)
            .FirstOrDefaultAsync(q => q.Id == id);
    }

    public async Task<Quiz> CreateQuizAsync(Quiz quiz)
    {
        await _context.Quizzes.AddAsync(quiz);
        await _context.SaveChangesAsync();
        return quiz;
    }

    public async Task<StudentQuizResult> SaveResultAsync(StudentQuizResult result)
    {
        await _context.QuizResults.AddAsync(result);
        await _context.SaveChangesAsync();
        return result;
    }

    public async Task<List<StudentQuizResult>> GetUserResultsAsync(Guid userId)
    {
        return await _context.QuizResults
            .Include(r => r.Quiz)
            .Where(r => r.User.Id == userId)
            .OrderByDescending(r => r.CompletedAt)
            .ToListAsync();
    }
}