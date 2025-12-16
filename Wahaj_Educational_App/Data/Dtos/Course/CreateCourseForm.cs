using System.ComponentModel.DataAnnotations;

namespace Wahaj_Educational_App.Data.Dtos.CourseDto;

public class CreateCourseForm
{
    [Required(ErrorMessage = "العنوان مطلوب.")]
    [MinLength(5)]
    public string? Title { get; set; }

    [Required(ErrorMessage = "الوصف مطلوب.")]
    [MinLength(20)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "السعر مطلوب.")]
    [Range(0, 999999.99, ErrorMessage = "يجب أن يكون السعر قيمة موجبة.")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "معرّف الفئة مطلوب.")]
    public Guid CategoryId { get; set; }

    public Guid? TeacherId { get; set; } 
    
    public string? CoverImageUrl { get; set; }
}