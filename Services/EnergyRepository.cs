using Microsoft.EntityFrameworkCore;
using M9AV3PROJECTE.Data;
using M9AV3PROJECTE.Models;

namespace M9AV3PROJECTE.Services;

public class EnergyRepository : IEnergyRepository
{
    private readonly ApplicationDbContext _context;

    public EnergyRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<CityConsumptionSummary>> GetCitySummariesAsync()
    {
        return await _context.EnergyConsumptions
            .GroupBy(e => e.City)
            .Select(group => new CityConsumptionSummary
            {
                City = group.Key,
                Registers = group.Count(),
                TotalKwh = group.Sum(x => x.Kwh),
                AverageKwh = group.Average(x => x.Kwh),
                Population = group.Max(x => x.Population)
            })
            .OrderByDescending(x => x.TotalKwh)
            .ToListAsync();
    }

    public async Task<EnergyCityDetailViewModel?> GetCityDetailAsync(string city)
    {
        var readings = await _context.EnergyConsumptions
            .Where(e => e.City.ToLower() == city.ToLower())
            .OrderByDescending(e => e.Month)
            .ToListAsync();

        if (readings.Count == 0)
        {
            return null;
        }

        var summary = new CityConsumptionSummary
        {
            City = readings[0].City,
            Registers = readings.Count,
            TotalKwh = readings.Sum(x => x.Kwh),
            AverageKwh = readings.Average(x => x.Kwh),
            Population = readings.Max(x => x.Population)
        };

        return new EnergyCityDetailViewModel
        {
            City = readings[0].City,
            Readings = readings,
            Summary = summary
        };
    }

    public async Task<List<EnergyConsumption>> GetLatestReadingsAsync(int take)
    {
        return await _context.EnergyConsumptions
            .OrderByDescending(e => e.Month)
            .ThenBy(e => e.City)
            .Take(take)
            .ToListAsync();
    }

    public Task<int> CountRecordsAsync()
    {
        return _context.EnergyConsumptions.CountAsync();
    }

    public async Task<double> GetGlobalAverageAsync()
    {
        return await _context.EnergyConsumptions.AverageAsync(x => x.Kwh);
    }
}
