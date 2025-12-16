using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wahaj_Educational_App.Data.Dtos.Course;
using Wahaj_Educational_App.Data.Dtos.CourseDto;
using Wahaj_Educational_App.Data.Dtos.Lesson;
using Wahaj_Educational_App.Entites;
using Wahaj_Educational_App.Helpers;
using Wahaj_Educational_App.Interface;

namespace Wahaj_Educational_App.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CourseController : Controller
{
private readonly ICourseService _courseService;

    public CourseController(ICourseService courseService)
    {
        _courseService = courseService;
    }
    
    [AllowAnonymous]
    [HttpGet("GetCourses")]
    public async Task<IActionResult> GetCourses([FromQuery] CourseFilterForm filter)
    {
        var (courses, error) = await _courseService.GetCoursesAsync(filter);
        
        if (error != null)
      
            return StatusCode(500, ApiResponse<object>.ErrorResponse(error));

        return Ok(ApiResponse<List<CourseDto>>.SuccessResponse(courses!));
    }
    
 
    [AllowAnonymous]
    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories()
    {
        var (categories, error) = await _courseService.GetAllCategoriesAsync();
        
        if (error != null)
            return StatusCode(500, ApiResponse<object>.ErrorResponse(error));

        return Ok(ApiResponse<List<CourseGategory>>.SuccessResponse(categories!));
    }


   
    [HttpGet("GetCourseDetails{id}")]
    public async Task<IActionResult> GetCourseDetails(Guid id)
    {
        
        var userIdClaim = User.FindFirst("id")?.Value;
        Guid? userId = Guid.TryParse(userIdClaim, out var guid) ? guid : null;
        
        var (course, error) = await _courseService.GetCourseDetailsAsync(id, userId);
        
        if (error != null)
            return NotFound(ApiResponse<object>.ErrorResponse(error));

        return Ok(ApiResponse<CourseDetailsForm>.SuccessResponse(course!));
    }

 
    [Authorize] 
    [HttpGet("lesson/{lessonId}")]
    public async Task<IActionResult> GetLesson(Guid lessonId)
    {
        var userIdClaim = User.FindFirst("id")?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized(ApiResponse<object>.ErrorResponse("Invalid token or missing User ID."));

        var (lesson, error) = await _courseService.GetLessonForViewingAsync(lessonId, userId);

        if (error != null)
            return StatusCode(403, ApiResponse<object>.ErrorResponse(error));

        return Ok(ApiResponse<LessonForm>.SuccessResponse(lesson!));
    }

  
    [Authorize(Roles = "Admin,Teacher")]
    [HttpPost ("CreateCourse" )]
    public async Task<IActionResult> CreateCourse([FromBody] CreateCourseForm form)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<object>.ErrorResponse(ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));
        
        
        var userIdClaim = User.FindFirst("id")?.Value;
        if (!Guid.TryParse(userIdClaim, out var teacherId))
            return Unauthorized(ApiResponse<object>.ErrorResponse("Invalid token or missing ID."));

        var (course, error) = await _courseService.CreateCourseAsync(form, teacherId);

        if (error != null)
            return BadRequest(ApiResponse<object>.ErrorResponse(error));

        return CreatedAtAction(nameof(GetCourseDetails), new { id = course!.Id }, ApiResponse<CourseDto>.SuccessResponse(course!));
    }


    [Authorize(Roles = "Admin,Teacher")]
    [HttpPut("UpdateCourse{id}")]
    public async Task<IActionResult> UpdateCourse(Guid id, [FromBody] UpdateCourseForm form)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<object>.ErrorResponse(ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));
        
        
        var (course, error) = await _courseService.UpdateCourseAsync(id, form);
        
        if (error != null)
            return NotFound(ApiResponse<object>.ErrorResponse(error));

        return Ok(ApiResponse<CourseDto>.SuccessResponse(course!, "Course updated successfully."));
    }

    
    [Authorize(Roles = "Admin,Teacher")]
    [HttpDelete("DeleteCourse{id}")]
    public async Task<IActionResult> DeleteCourse(Guid id)
    {
        var (success, error) = await _courseService.DeleteCourseAsync(id); 

        if (error != null)
            return NotFound(ApiResponse<object>.ErrorResponse(error));

        return Ok(ApiResponse<object>.SuccessResponse(null, "Course deleted successfully."));
    }
}