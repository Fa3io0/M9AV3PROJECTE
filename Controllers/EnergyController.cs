using Microsoft.AspNetCore.Mvc;
using M9AV3PROJECTE.Models;
using M9AV3PROJECTE.Services;

namespace M9AV3PROJECTE.Controllers;

[Route("energia")]
public class EnergyController : Controller
{
    private readonly IEnergyRepository _repository;
    private readonly IWeatherService _weatherService;

    public EnergyController(IEnergyRepository repository, IWeatherService weatherService)
    {
        _repository = repository;
        _weatherService = weatherService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var summaries = await _repository.GetCitySummariesAsync();
        var weather = await _weatherService.GetWeatherForCityAsync("Barcelona");

        var model = new EnergyDashboardViewModel
        {
            CitySummaries = summaries,
            RecentReadings = await _repository.GetLatestReadingsAsync(8),
            TotalRecords = await _repository.CountRecordsAsync(),
            GlobalAverageKwh = await _repository.GetGlobalAverageAsync(),
            Weather = weather,
            GeneratedAt = DateTime.UtcNow
        };

        return View(model);
    }

    [HttpGet("ciutats")]
    public async Task<IActionResult> Cities()
    {
        var model = await _repository.GetCitySummariesAsync();
        return View(model);
    }

    [HttpGet("detall/{city}")]
    public async Task<IActionResult> Detail(string city)
    {
        var model = await _repository.GetCityDetailAsync(city);

        if (model == null)
        {
            return NotFound();
        }

        model.Weather = await _weatherService.GetWeatherForCityAsync(model.City);
        return View(model);
    }

    [HttpGet("api")]
    public async Task<IActionResult> ApiInspector(string city = "Barcelona")
    {
        var model = await _weatherService.GetWeatherForCityAsync(city);

        if (model == null)
        {
            model = new WeatherSnapshot
            {
                City = city,
                ComfortLabel = "Unavailable",
                SourceJson = "{ }",
                RetrievedAt = DateTime.UtcNow
            };
        }

        return View(model);
    }
}
