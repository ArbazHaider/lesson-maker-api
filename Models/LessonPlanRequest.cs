namespace LessonPlanApi.Models;

public class LessonPlanRequest
{
    public string Subject { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public string? LearningStyle { get; set; }
    public string? SpecialRequirements { get; set; }
    public string? UserId { get; set; } 
}