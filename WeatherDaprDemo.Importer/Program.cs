using Dapr;
using WeatherDaprDemo.Importer;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddDaprClient();

var app = builder.Build();
var logger = app.Services.GetRequiredService<ILogger<Program>>();

// app.UseHttpsRedirection();

app.MapPost("/weather", [Topic("pubsub", "weather")] async (OpenWeatherResponse data) =>
{
    logger.LogInformation("Received weather data: {Data}", data);
    return Results.Ok();
});

app.MapSubscribeHandler();
app.Run();
