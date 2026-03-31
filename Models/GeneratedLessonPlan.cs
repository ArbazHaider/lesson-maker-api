using System.Text.Json.Serialization;

namespace LessonPlanApi.Models;

public class GeneratedLessonPlan
{
    public string Title { get; set; } = string.Empty;
    public List<string> Objectives { get; set; } = new();
    public Activity Warmup { get; set; } = new();
    public List<Activity> MainContent { get; set; } = new();
    public Activity Assessment { get; set; } = new();
    public string Homework { get; set; } = string.Empty;
    public string TeacherNotes { get; set; } = string.Empty;
}

public class Activity 
{
    public int Duration { get; set; }
    public string ActivityName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string>? Materials { get; set; }
}

public class AnthropicResponse
{
    [JsonPropertyName("content")]
    public List<AnthropicContent> Content { get; set; } = new();
}

public class AnthropicContent
{
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;
}