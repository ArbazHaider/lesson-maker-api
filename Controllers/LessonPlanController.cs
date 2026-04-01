using Microsoft.AspNetCore.Mvc;
using LessonPlanApi.Models;
using LessonPlanApi.Services;

namespace LessonPlanApi.Controllers;

[ApiController]
[Route("api/lessonplan")]
public class LessonPlanController : ControllerBase
{
    private readonly IAIService _aiService;

    public LessonPlanController(IAIService aiService)
    {
        _aiService = aiService;
    }

    [HttpPost("generate")]
    public async Task<IActionResult> Generate([FromBody] LessonPlanRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Subject) || string.IsNullOrWhiteSpace(request.GradeLevel))
            return BadRequest("Subject and grade level are required.");

        try
        {
            // Ask the AI to generate the plan
            var generatedPlan = await _aiService.GenerateLessonPlan(request);
            
            // Return it directly to the React frontend
            return Ok(generatedPlan);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Something went wrong: {ex.Message}");
        }
    }
}