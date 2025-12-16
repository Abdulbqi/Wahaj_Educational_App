namespace Wahaj_Educational_App.Data.Dtos.CourseDto;

public class CourseDto :BaseDto<Guid>
{
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? CoverImageUrl { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string TeacherName { get; set; } = string.Empty;
    public int LessonsCount { get; set; } 
}