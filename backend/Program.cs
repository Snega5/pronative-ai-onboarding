var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("ReactApp");

app.MapGet("/health", () =>
{
    return new { status = "healthy" };
});

app.MapPost("/chat", (ChatRequest request) =>
{
    return new
    {
        reply = $"You said: {request.Message}"
    };
});

app.Run();

record ChatRequest(string Message);