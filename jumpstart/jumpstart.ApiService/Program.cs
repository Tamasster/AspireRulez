using jumpstart.ApiService;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddProblemDetails();

builder.AddNpgsqlDbContext<CounterDbContext>("postgresdb");

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<CounterDbContext>();
    context.Database.EnsureCreated();
}

string[] summaries = ["Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"];

app.MapGet("/", () => "API service is running. Navigate to /weatherforecast to see sample data.");

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.MapPost("/counter", async (int value, CounterDbContext db, ILogger<Program> logger) =>
{
    var counter = new Counter { Value = value };
    db.Counters.Add(counter);
    await db.SaveChangesAsync();
    logger.LogInformation("Saved counter value: {Value} to database.", value);
    return Results.Ok(counter);
})
.WithName("SaveCounter");

app.MapGet("/counter", async (CounterDbContext db, ILogger<Program> logger) =>
    {
        var count = await db.Counters.OrderByDescending(c => c.Id).FirstOrDefaultAsync();
        var value = count?.Value ?? 0;
        logger.LogInformation("Current counter value in DB: {Value} .", value);
        return Results.Ok(value);
    })
    .WithName("GetCounter");

app.MapDefaultEndpoints();

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
