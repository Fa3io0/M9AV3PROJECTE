namespace M9AV3PROJECTE.Models;

public class EnergyDashboardViewModel
{
    public List<CityConsumptionSummary> CitySummaries { get; set; } = [];
    public List<EnergyConsumption> RecentReadings { get; set; } = [];
    public WeatherSnapshot? Weather { get; set; }
    public double GlobalAverageKwh { get; set; }
    public int TotalRecords { get; set; }
    public DateTime GeneratedAt { get; set; }
}
