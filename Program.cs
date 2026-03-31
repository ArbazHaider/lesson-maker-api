using LessonPlanApi.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Add Controllers
builder.Services.AddControllers();

// 2. Add CORS so React can talk to this API
builder.Services.AddCors(options => {
    options.AddPolicy("AllowFrontend", policy => {
        policy.WithOrigins("http://localhost:5173", "https://lesson-maker-frontend.vercel.app/ , https://lesson-maker-frontend.vercel.app")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});



// 3. Register your AI Service
builder.Services.AddHttpClient<IAIService, AIService>();

var app = builder.Build();

// 4. Use the CORS policy you defined above
app.UseCors("AllowFrontend");

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();