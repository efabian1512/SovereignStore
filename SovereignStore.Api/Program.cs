using Scalar.AspNetCore;
using SovereignStore.Api.Endpoints;
using SovereignStore.Api.Middlewares;
using SovereignStore.Application;
using SovereignStore.Application.Common.Interfaces;
using SovereignStore.Application.Products.Commands;
using SovereignStore.Infrastructure;
using SovereignStore.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Register MediatR by scanning the Application assembly
//builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(SovereignStore.Application.AssemblyReference).Assembly));
builder.Services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<AppDbContext>());
//builder.Services.AddScoped<CreateProductCommand>;

builder.Services.AddExceptionHandler<CustomExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);
builder.Services.AddControllers();

var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Add Scalar OpenAPI UI endpoint
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapCategoryEndpoints();

app.MapControllers();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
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

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
