using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WeatherDaprDemo.Sync;

var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();

builder.Services.AddDaprClient();
builder.Services.AddSingleton<OpenWeatherApi>();

var app = builder.Build();
var logger = app.Services.GetRequiredService<ILogger<Program>>();

var payload = await OpenWeatherApi.Get(logger);

await app.Services.GetRequiredService<Dapr.Client.DaprClient>()
    .PublishEventAsync("pubsub", "weather", payload);