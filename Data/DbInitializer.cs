using M9AV3PROJECTE.Models;

namespace M9AV3PROJECTE.Data;

public static class DbInitializer
{
    public static void Seed(ApplicationDbContext context)
    {
        if (context.EnergyConsumptions.Any())
        {
            return;
        }

        var seedData = new List<EnergyConsumption>
        {
            new() { City = "Barcelona", Sector = "Residential", Month = new DateTime(2026, 1, 1), Kwh = 12000, Population = 1620000 },
            new() { City = "Barcelona", Sector = "Commercial", Month = new DateTime(2026, 2, 1), Kwh = 13850, Population = 1620000 },
            new() { City = "Girona", Sector = "Residential", Month = new DateTime(2026, 1, 1), Kwh = 4200, Population = 103000 },
            new() { City = "Girona", Sector = "Industrial", Month = new DateTime(2026, 2, 1), Kwh = 5100, Population = 103000 },
            new() { City = "Tarragona", Sector = "Residential", Month = new DateTime(2026, 1, 1), Kwh = 3900, Population = 137000 },
            new() { City = "Tarragona", Sector = "Industrial", Month = new DateTime(2026, 2, 1), Kwh = 6100, Population = 137000 },
            new() { City = "Lleida", Sector = "Residential", Month = new DateTime(2026, 1, 1), Kwh = 2800, Population = 141000 },
            new() { City = "Lleida", Sector = "Commercial", Month = new DateTime(2026, 2, 1), Kwh = 3150, Population = 141000 },
            new() { City = "Sabadell", Sector = "Residential", Month = new DateTime(2026, 1, 1), Kwh = 3200, Population = 216000 },
            new() { City = "Sabadell", Sector = "Commercial", Month = new DateTime(2026, 2, 1), Kwh = 3680, Population = 216000 },
            new() { City = "Terrassa", Sector = "Residential", Month = new DateTime(2026, 1, 1), Kwh = 3050, Population = 227000 },
            new() { City = "Terrassa", Sector = "Industrial", Month = new DateTime(2026, 2, 1), Kwh = 4750, Population = 227000 }
        };

        context.EnergyConsumptions.AddRange(seedData);
        context.SaveChanges();
    }
}
