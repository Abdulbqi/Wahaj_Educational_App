using AutoMapper;
using Wahaj_Educational_App.Data.Dtos.CourseDto;
using Wahaj_Educational_App.Data.Dtos.Lesson;
using Wahaj_Educational_App.Entites;

namespace Wahaj_Educational_App.Helpers;

public class CourseMappingProfile : Profile
{
    public CourseMappingProfile()
    {
        CreateMap<Course, CourseDto>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
            .ForMember(dest => dest.TeacherName, opt => opt.MapFrom(src => src.Teacher!.FullName))
            .ForMember(dest => dest.LessonsCount, opt => opt.MapFrom(src => src.Lessons!.Count));

        CreateMap<Course, CourseDetailsForm>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category!.Name))
            .ForMember(dest => dest.TeacherName, opt => opt.MapFrom(src => src.Teacher!.FullName))
            .ForMember(dest => dest.TeacherRating, opt => opt.MapFrom(src => 4.5m)) // قيمة افتراضية لحين تطبيق نظام التقييم
            .ForMember(dest => dest.Lessons, opt => opt.MapFrom(src => src.Lessons));


        // Forms --> Entity
        CreateMap<CreateCourseForm, Course>();
        
        // Lesson Entity <--> DTO
        CreateMap<Lesson, LessonForm>()
            .ForMember(dest => dest.Duration, opt => opt.MapFrom(src => src.Duration.ToString(@"hh\:mm\:ss")));
    }
    
}