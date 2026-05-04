using M9AV3PROJECTE.Models;

namespace M9AV3PROJECTE.Services;

public interface IEnergyRepository
{
    Task<List<CityConsumptionSummary>> GetCitySummariesAsync();
    Task<EnergyCityDetailViewModel?> GetCityDetailAsync(string city);
    Task<List<EnergyConsumption>> GetLatestReadingsAsync(int take);
    Task<int> CountRecordsAsync();
    Task<double> GetGlobalAverageAsync();
}
