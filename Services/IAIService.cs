using LessonPlanApi.Models;

namespace LessonPlanApi.Services;

public interface IAIService
{
    Task<GeneratedLessonPlan?> GenerateLessonPlan(LessonPlanRequest request);
}