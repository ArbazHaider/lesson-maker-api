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
        // This pulls the key from appsettings.json
        _apiKey = config["ClaudeApiKey"] ?? throw new ArgumentNullException("ClaudeApiKey is missing in appsettings.json!");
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
            model = "claude-3-sonnet-20240229", // Or whichever Claude model you prefer
            max_tokens = 2000,
            messages = new[] { new { role = "user", content = prompt } }
        };

        _http.DefaultRequestHeaders.Clear();
        _http.DefaultRequestHeaders.Add("x-api-key", _apiKey);
        _http.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");

        var response = await _http.PostAsJsonAsync("https://api.anthropic.com/v1/messages", requestBody);
        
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