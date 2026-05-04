namespace M9AV3PROJECTE.Models;

public class CityConsumptionSummary
{
    public string City { get; set; } = string.Empty;
    public int Registers { get; set; }
    public double TotalKwh { get; set; }
    public double AverageKwh { get; set; }
    public int Population { get; set; }

    public double KwhPerPerson => Population == 0 ? 0 : AverageKwh / Population;
}
