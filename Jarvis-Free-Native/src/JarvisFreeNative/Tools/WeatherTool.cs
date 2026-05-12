using System.Text.Json;
using JarvisFreeNative.Core;

namespace JarvisFreeNative.Tools;

public sealed class WeatherTool
{
    private readonly AssistantConfig _config;
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(12) };

    public WeatherTool(AssistantConfig config)
    {
        _config = config;
    }

    public async Task<string> ShowAsync(CancellationToken cancellationToken = default)
    {
        var key = Environment.GetEnvironmentVariable("OPENWEATHER_API_KEY");
        if (string.IsNullOrWhiteSpace(key))
        {
            return "Väderverktyget finns, men OPENWEATHER_API_KEY saknas som miljövariabel. " +
                   "Jag kopierar inte värden från Free Jarvis .env.";
        }

        var city = string.IsNullOrWhiteSpace(_config.City) ? "Stockholm" : _config.City;
        var url = "https://api.openweathermap.org/data/2.5/weather?q=" +
                  Uri.EscapeDataString(city) +
                  "&appid=" + Uri.EscapeDataString(key) +
                  "&units=metric&lang=sv";

        try
        {
            using var response = await Http.GetAsync(url, cancellationToken);
            if (!response.IsSuccessStatusCode)
                return "OpenWeather svarade med fel: " + (int)response.StatusCode;

            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            using var doc = JsonDocument.Parse(body);
            var temp = doc.RootElement.GetProperty("main").GetProperty("temp").GetDouble();
            var desc = doc.RootElement.GetProperty("weather")[0].GetProperty("description").GetString();
            return "Väder i " + city + ": " + Math.Round(temp, 1) + " °C, " + desc + ".";
        }
        catch (Exception ex)
        {
            return "Väderverktyget misslyckades: " + ex.Message;
        }
    }
}
