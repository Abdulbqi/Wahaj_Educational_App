using Wahaj_Educational_App.Data.Dtos.Lesson;

namespace Wahaj_Educational_App.Data.Dtos.CourseDto;

public class CourseDetailsForm
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? CoverImageUrl { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string TeacherName { get; set; } = string.Empty;
    public decimal TeacherRating { get; set; }
    public bool IsEnrolled { get; set; } // هل الطالب الحالي مشترك؟
    public ICollection<LessonForm>? Lessons { get; set; }
}