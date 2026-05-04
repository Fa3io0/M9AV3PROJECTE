namespace M9AV3PROJECTE.Models;

public class EnergyCityDetailViewModel
{
    public string City { get; set; } = string.Empty;
    public List<EnergyConsumption> Readings { get; set; } = [];
    public CityConsumptionSummary Summary { get; set; } = new();
    public WeatherSnapshot? Weather { get; set; }
}
