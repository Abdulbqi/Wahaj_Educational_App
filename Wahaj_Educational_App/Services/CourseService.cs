using AutoMapper;
using Wahaj_Educational_App.Data;
using Wahaj_Educational_App.Data.Dtos.Course;
using Wahaj_Educational_App.Data.Dtos.CourseDto;
using Wahaj_Educational_App.Data.Dtos.Lesson;
using Wahaj_Educational_App.Entites;
using Wahaj_Educational_App.Interface;
using Wahaj_Educational_App.Repositories;

namespace Wahaj_Educational_App.Services;

public class CourseService : ICourseService
{
    
    private readonly ICourseRepository _courseRepo;
    private readonly IUserRepositroy _userRepo; 
    private readonly IMapper _mapper;

    public CourseService(ICourseRepository courseRepo, IUserRepositroy userRepo, IMapper mapper)
    {
        _courseRepo = courseRepo;
        _userRepo = userRepo;
        _mapper = mapper;
    }

    public async Task<(CourseDto? Course, string? Error)> CreateCourseAsync(CreateCourseForm form, Guid teacherId)
    {
        try
        {
            
            var teacher = await _userRepo.GetByIdAsync(teacherId);
          
            if (teacher == null || teacher.Role != UserRole.Admin) 
            {
                return (null, "Only Admins can create courses.");
            }
            
            
            var course = _mapper.Map<Course>(form);
            course.TeacherId = teacherId;

            
            var newCourse = await _courseRepo.AddCourseAsync(course);
            
            
            var createdCourseWithDetails = await _courseRepo.GetCourseByIdAsync(newCourse.Id);

            return (_mapper.Map<CourseDto>(createdCourseWithDetails), null);
        }
        catch (Exception ex)
        {
            return (null, $"An error occurred during course creation: {ex.Message}");
        }
    }

    public async Task<(CourseDto? Course, string? Error)> UpdateCourseAsync(Guid courseId, UpdateCourseForm form)
    {
        try
        {
            var courseToUpdate = await _courseRepo.GetCourseByIdAsync(courseId);
            if (courseToUpdate == null)
                return (null, "Course not found."); 
            
            _mapper.Map(form, courseToUpdate);
            
            var updatedCourse = await _courseRepo.UpdateCourseAsync(courseToUpdate);
            
            var updatedCourseWithDetails = await _courseRepo.GetCourseByIdAsync(updatedCourse.Id);

            return (_mapper.Map<CourseDto>(updatedCourseWithDetails), null);
        }
        catch (Exception ex)
        {
            return (null, $"An error occurred during course update: {ex.Message}");
        }
    }

   
    public async Task<(List<CourseDto>? Courses, string? Error)> GetCoursesAsync(CourseFilterForm filter)
    {
        try
        {
            var courses = await _courseRepo.GetFilteredCoursesAsync(filter);
            
            var dtos = _mapper.Map<List<CourseDto>>(courses);
            
            return (dtos, null);
        }
        catch (Exception ex)
        {
            return (null, $"An error occurred while fetching courses: {ex.Message}");
        }
    }

    public async Task<(List<CourseGategory>? Categories, string? Error)> GetAllCategoriesAsync()
    {
        try
        {
            var categories = await _courseRepo.GetAllCategoriesAsync();
            
            return (categories, null);
        }
        catch (Exception ex)
        {
            return (null, $"An error occurred while fetching categories: {ex.Message}");
        }
    }

    public async Task<(CourseDetailsForm? Course, string? Error)> GetCourseDetailsAsync(Guid courseId, Guid? userId)
    {
        var course = await _courseRepo.GetCourseDetailsWithLessonsAsync(courseId);
        if (course == null)
            return (null, "Course not found.");
        
        var dto = _mapper.Map<CourseDetailsForm>(course);
        
        if (userId.HasValue)
        {
            dto.IsEnrolled = await IsUserEnrolledAsync(userId.Value, courseId);
            
            if (!dto.IsEnrolled)
            {
                if (dto.Lessons != null)
                {
                    foreach (var lesson in dto.Lessons)
                    {
                        lesson.VideoUrl = null; 
                    }
                }
            }
        }
        
        return (dto, null);
    }
    
   
    public async Task<(LessonForm? Lesson, string? Error)> GetLessonForViewingAsync(Guid lessonId, Guid userId)
    {
        try
        {
            var lesson = await _courseRepo.GetLessonByIdWithCourseAsync(lessonId); 

            if (lesson == null)
                return (null, "Lesson not found.");

          
            bool isEnrolled = await IsUserEnrolledAsync(userId, lesson.CourseId);

            if (!isEnrolled)
            {
                return (null, "You are not enrolled in this course. Please purchase the course to view lessons.");
            }

         
            return (_mapper.Map<LessonForm>(lesson), null);
        }
        catch (Exception ex)
        {
            return (null, $"An error occurred: {ex.Message}");
        }
    }

    

    public async Task<bool> IsUserEnrolledAsync(Guid userId, Guid courseId)
    {
     
        var enrollment = await _courseRepo.GetEnrollmentAsync(userId, courseId);
        return enrollment != null && enrollment.IsActive;
    }
    public async Task<(bool success, string? error)> DeleteCourseAsync(Guid courseId)
    {
        try
        {
            var course = await _courseRepo.GetCourseByIdAsync(courseId);
            if (course == null)
                return (false, "Course not found.");

            bool deleted = await _courseRepo.DeleteCourseAsync(courseId);
            if (!deleted)
                return (false, "Failed to delete the course.");

            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, $"An error occurred during course deletion: {ex.Message}");
        }
    }
}