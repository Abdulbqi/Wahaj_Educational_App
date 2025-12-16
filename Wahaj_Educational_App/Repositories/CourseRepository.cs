using Microsoft.EntityFrameworkCore;
using Wahaj_Educational_App.Data;
using Wahaj_Educational_App.Data.Dtos.Course;
using Wahaj_Educational_App.Entites;
using Wahaj_Educational_App.Interface;

public class CourseRepository : ICourseRepository
{
    private readonly DataContext _context;

    public CourseRepository(DataContext context)
    {
        _context = context;
    }


    public async Task<Course> AddCourseAsync(Course course)
    {
        await _context.Courses.AddAsync(course);
        await _context.SaveChangesAsync();
        return course;
    }

    public async Task<Course?> GetCourseByIdAsync(Guid id)
    {
        return await _context.Courses
            .Include(c => c.Category)
            .Include(c => c.Teacher)
            .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);
    }

    public async Task<Course> UpdateCourseAsync(Course course)
    {
        course.UpdatedAt = DateTime.UtcNow;
        _context.Courses.Update(course);
        await _context.SaveChangesAsync();
        return course;
    }

    public async Task<bool> DeleteCourseAsync(Guid id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course == null)
            return false;

        course.IsActive = false;
        course.UpdatedAt = DateTime.UtcNow;


        await _context.SaveChangesAsync();
        return true;
    }


    public async Task<List<Course>> GetFilteredCoursesAsync(CourseFilterForm filter)
    {
        var query = _context.Courses
            .Include(c => c.Category)
            .Include(c => c.Teacher)
            .Where(c => c.IsActive)
            .AsQueryable();


        if (!string.IsNullOrEmpty(filter.SearchTerm))
            query = query.Where(c => c.Title.Contains(filter.SearchTerm) ||
                                     c.Description.Contains(filter.SearchTerm));


        if (filter.CategoryId.HasValue) query = query.Where(c => c.CategoryId == filter.CategoryId.Value);


        if (filter.MinPrice.HasValue) query = query.Where(c => c.Price >= filter.MinPrice.Value);
        if (filter.MaxPrice.HasValue) query = query.Where(c => c.Price <= filter.MaxPrice.Value);

        query = filter.SortBy?.ToLower() switch
        {
            "price" => filter.IsAscending ? query.OrderBy(c => c.Price) : query.OrderByDescending(c => c.Price),
            "newest" => filter.IsAscending
                ? query.OrderBy(c => c.CreatedAt)
                : query.OrderByDescending(c => c.CreatedAt),
            _ => filter.IsAscending
                ? query.OrderBy(c => c.Title)
                : query.OrderByDescending(c => c.Title) // الترتيب الافتراضي حسب العنوان
        };


        query = query.Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize);

        return await query.ToListAsync();
    }


    public async Task<Course?> GetCourseDetailsWithLessonsAsync(Guid id)
    {
        return await _context.Courses
            .Include(c => c.Category)
            .Include(c => c.Teacher)
            .Include(c => c.Lessons.OrderBy(l => l.LessonOrder)) // تضمين الدروس و ترتيبها
            .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);
    }


    public async Task<List<CourseGategory>> GetAllCategoriesAsync()
    {
        return await _context.Categories.OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<UserEnrollment?> GetEnrollmentAsync(Guid userId, Guid courseId)
    {
        return await _context.UserEnrollments
            .FirstOrDefaultAsync(e => e.UserId == userId &&
                                      e.CourseId == courseId &&
                                      e.IsActive);
    }


    public async Task<UserEnrollment> AddEnrollmentAsync(UserEnrollment enrollment)
    {
        await _context.UserEnrollments.AddAsync(enrollment);
        await _context.SaveChangesAsync();
        return enrollment;
    }

    public async Task<Lesson?> GetLessonByIdWithCourseAsync(Guid lessonId)
    {
        return await _context.Lessons
            .Include(l => l.Course)
            .FirstOrDefaultAsync(l => l.Id == lessonId);
    }

    public IQueryable<Lesson> GetLessonsQuery()
    {
        return _context.Lessons.AsQueryable();
    }
}