using Wahaj_Educational_App.Data.Dtos.Course;
using Wahaj_Educational_App.Entites;

namespace Wahaj_Educational_App.Interface;

public interface ICourseRepository
{
    Task<Course> AddCourseAsync(Course course);
    Task<Course?> GetCourseByIdAsync(Guid id);
    Task<Course> UpdateCourseAsync(Course course);
    Task<bool> DeleteCourseAsync(Guid id);
    Task<List<Course>> GetFilteredCoursesAsync(CourseFilterForm filter);
    Task<Course?> GetCourseDetailsWithLessonsAsync(Guid id);
    Task<List<CourseGategory>> GetAllCategoriesAsync();
    Task<UserEnrollment?> GetEnrollmentAsync(Guid userId, Guid courseId);
    Task<UserEnrollment> AddEnrollmentAsync(UserEnrollment enrollment);
    IQueryable<Lesson> GetLessonsQuery();
    Task<Lesson?> GetLessonByIdWithCourseAsync(Guid lessonId);
}