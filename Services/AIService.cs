using System.Text.Json;
using System.Text.RegularExpressions;
using LessonPlanApi.Models;

namespace LessonPlanApi.Services;

public class AIService : IAIService
{
    private readonly HttpClient _http;
    private readonly string _apiKey;

    public AIService(IConfiguration config, HttpClient http)
    {
        _http = http;
        // This pulls the key from appsettings.json locally, or Variables in Railway
        _apiKey = config["ClaudeApiKey"] ?? throw new ArgumentNullException("ClaudeApiKey is missing!");
    }

    public async Task<GeneratedLessonPlan?> GenerateLessonPlan(LessonPlanRequest request)
    {
        var prompt = $$"""
            You are an expert curriculum designer. Create a detailed lesson plan.
            
            Subject: {{request.Subject}}
            Grade Level: {{request.GradeLevel}}
            Duration: {{request.DurationMinutes}} minutes
            Learning Style: {{request.LearningStyle ?? "mixed"}}
            Special Requirements: {{request.SpecialRequirements ?? "none"}}
            
            Return ONLY valid JSON in this exact structure:
            {
              "title": "...",
              "objectives": ["...", "..."],
              "warmup": { "duration": 5, "activityName": "...", "description": "..." },
              "mainContent": [
                { "duration": 20, "activityName": "...", "description": "...", "materials": ["..."] }
              ],
              "assessment": { "duration": 10, "activityName": "...", "description": "..." },
              "homework": "...",
              "teacherNotes": "..."
            }
            """;

        var requestBody = new
        {
            model = "claude-3-sonnet-20240229",
            max_tokens = 2000,
            messages = new[] { new { role = "user", content = prompt } }
        };

        // FIX: Tell .NET to leave your variable names exactly as you typed them (no camelCase)
        var jsonOptions = new JsonSerializerOptions 
        { 
            PropertyNamingPolicy = null 
        };

        _http.DefaultRequestHeaders.Clear();
        _http.DefaultRequestHeaders.Add("x-api-key", _apiKey);
        _http.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");

        // FIX: Pass the jsonOptions into the Post request
        var response = await _http.PostAsJsonAsync("https://api.anthropic.com/v1/messages", requestBody, jsonOptions);
        
        if (!response.IsSuccessStatusCode)
        {
            var errorText = await response.Content.ReadAsStringAsync();
            throw new Exception($"API Error: {errorText}");
        }

        var result = await response.Content.ReadFromJsonAsync<AnthropicResponse>();
        var rawText = result?.Content[0]?.Text ?? "";

        // The Regex fix to strip out polite AI text!
        var match = Regex.Match(rawText, @"\{[\s\S]*\}");
        var jsonText = match.Success ? match.Value : rawText;

        return JsonSerializer.Deserialize<GeneratedLessonPlan>(jsonText, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }
}