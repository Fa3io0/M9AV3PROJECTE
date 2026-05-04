using System.ComponentModel.DataAnnotations;

namespace M9AV3PROJECTE.Models;

public class EnergyConsumption
{
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    public string City { get; set; } = string.Empty;

    [Required]
    [StringLength(40)]
    public string Sector { get; set; } = string.Empty;

    [Required]
    public DateTime Month { get; set; }

    [Range(0.01, 9999999)]
    public double Kwh { get; set; }

    [Range(1, 99999999)]
    public int Population { get; set; }

    public double CalculateKwhPerPerson()
    {
        return Population == 0 ? 0 : Kwh / Population;
    }

    public double EstimateYearlyConsumption()
    {
        return Kwh * 12;
    }
}
