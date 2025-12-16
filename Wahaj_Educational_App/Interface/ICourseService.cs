using Wahaj_Educational_App.Data.Dtos.Course;
using Wahaj_Educational_App.Data.Dtos.CourseDto;
using Wahaj_Educational_App.Data.Dtos.Lesson;
using Wahaj_Educational_App.Entites;

namespace Wahaj_Educational_App.Interface;

public interface ICourseService 
{
    
    Task<(List<CourseDto>? Courses, string? Error)> GetCoursesAsync(CourseFilterForm filter);
    Task<(CourseDetailsForm? Course, string? Error)> GetCourseDetailsAsync(Guid courseId, Guid? userId);
    Task<(List<CourseGategory>? Categories, string? Error)> GetAllCategoriesAsync(); 
    
    Task<(CourseDto? Course, string? Error)> CreateCourseAsync(CreateCourseForm form, Guid teacherId);
    Task<(CourseDto? Course, string? Error)> UpdateCourseAsync(Guid courseId, UpdateCourseForm form);
    
    Task<(LessonForm? Lesson, string? Error)> GetLessonForViewingAsync(Guid lessonId, Guid userId);
    Task<bool> IsUserEnrolledAsync(Guid userId, Guid courseId);
    Task<(bool success, string? error)> DeleteCourseAsync(Guid courseId);
    
}