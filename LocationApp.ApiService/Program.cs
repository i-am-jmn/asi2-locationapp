using FluentValidation;
using LocationApp.ApiService.Data;
using LocationApp.ApiService.Features.Location.Cancel;
using LocationApp.ApiService.Features.Location.GetCatalogue;
using LocationApp.ApiService.Features.Location.Reserver;
using LocationApp.ApiService.Features.Location.Services;
using LocationApp.ApiService.Features.Voitures.Create;
using LocationApp.ApiService.Features.Voitures.GetDetail;
using LocationApp.ApiService.Features.Voitures.GetCatalogue;
using LocationApp.ApiService.Features.Voitures.UpdatePartial;
using LocationApp.ApiService.Features.Voitures.UpdateWhole;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

builder.AddNpgsqlDbContext<RentalDbContext>("RentalDb");

// Add services to the container.
builder.Services.AddProblemDetails();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<LocationService>();
builder.Services.AddHttpClient<PaiementClient>(client =>
    client.BaseAddress = new Uri("http://paiementservice"));

builder.Services.AddValidatorsFromAssemblyContaining<ReserverRequestValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateVoitureRequestValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<UpdatePartialVoitureRequestValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<UpdateWholeVoitureRequestValidator>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("Location Auto API")
            .WithTheme(ScalarTheme.Moon)
            .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
}

string[] summaries =
    ["Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"];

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

app.MapDefaultEndpoints();

app.MapListVoitures();
app.MapGetVoiture();
app.MapCreateVoiture();
app.MapUpdateWholeVoiture();
app.MapUpdatePartialVoiture();

app.MapReserver();
app.MapListLocations();
app.MapCancelLocation();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<RentalDbContext>();
        await context.Database.CanConnectAsync();
        await context.Database.MigrateAsync();
        await SeedData.Initialize(context);
        Console.WriteLine("DB prête et remplie");
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Erreur lors de l'initialisation de la BD.");
    }
}

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}