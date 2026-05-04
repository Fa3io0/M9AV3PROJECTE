namespace M9AV3PROJECTE.Models;

public class WeatherSnapshot
{
    public string City { get; set; } = string.Empty;
    public double TemperatureC { get; set; }
    public int Humidity { get; set; }
    public double WindKmh { get; set; }
    public string ComfortLabel { get; set; } = string.Empty;
    public string SourceJson { get; set; } = string.Empty;
    public DateTime RetrievedAt { get; set; }
}
