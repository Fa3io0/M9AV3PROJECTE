using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using M9AV3PROJECTE.Models;

namespace M9AV3PROJECTE.Services;

public class OpenMeteoWeatherService : IWeatherService
{
    private readonly HttpClient _httpClient;

    private static readonly Dictionary<string, (double lat, double lon)> Coordinates = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Barcelona"] = (41.3888, 2.1590),
        ["Girona"] = (41.9831, 2.8249),
        ["Tarragona"] = (41.1189, 1.2445),
        ["Lleida"] = (41.6167, 0.6222),
        ["Sabadell"] = (41.5463, 2.1086),
        ["Terrassa"] = (41.5609, 2.0104)
    };

    public OpenMeteoWeatherService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<WeatherSnapshot?> GetWeatherForCityAsync(string city)
    {
        if (!Coordinates.TryGetValue(city, out var location))
        {
            return null;
        }

        var endpoint = $"forecast?latitude={location.lat}&longitude={location.lon}&current=temperature_2m,relative_humidity_2m,wind_speed_10m";

        using var response = await _httpClient.GetAsync(endpoint);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var json = await response.Content.ReadAsStringAsync();
        var root = JObject.Parse(json);
        var current = root["current"];

        if (current == null)
        {
            return null;
        }

        var temp = current.Value<double?>("temperature_2m") ?? 0;
        var humidity = current.Value<int?>("relative_humidity_2m") ?? 0;
        var wind = current.Value<double?>("wind_speed_10m") ?? 0;

        return new WeatherSnapshot
        {
            City = city,
            TemperatureC = temp,
            Humidity = humidity,
            WindKmh = wind,
            ComfortLabel = BuildComfortLabel(temp, humidity),
            SourceJson = JsonConvert.SerializeObject(current, Formatting.Indented),
            RetrievedAt = DateTime.UtcNow
        };
    }

    private static string BuildComfortLabel(double temperature, int humidity)
    {
        if (temperature >= 18 && temperature <= 26 && humidity <= 65)
        {
            return "Comfortable";
        }

        if (temperature < 18)
        {
            return "Fresh";
        }

        if (humidity > 70)
        {
            return "Humid";
        }

        return "Warm";
    }
}
