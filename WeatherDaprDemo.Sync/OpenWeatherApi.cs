using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace WeatherDaprDemo.Sync;

public class OpenWeatherApi
{
    public static async Task<OpenWeatherResponse> Get(ILogger logger)
    {
        const string apiKey = "<key here>";
        const double lat = 52.921594;
        const double lon = -1.476851;

        var url = $"https://api.openweathermap.org/data/2.5/weather?lat={lat}&lon={lon}&appid={apiKey}";

        using var http = new HttpClient();
        var json = await http.GetStringAsync(url);

        var weather = JsonSerializer.Deserialize<OpenWeatherResponse>(json)!;

        logger.LogInformation("Weather in {City}: {Description}, Temp: {Temp}K",
            weather.Name, weather.Weather[0].Description, weather.Main.Temp);

        return weather;
    }
}