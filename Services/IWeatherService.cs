using M9AV3PROJECTE.Models;

namespace M9AV3PROJECTE.Services;

public interface IWeatherService
{
    Task<WeatherSnapshot?> GetWeatherForCityAsync(string city);
}
