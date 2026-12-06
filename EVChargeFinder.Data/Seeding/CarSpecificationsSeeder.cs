
namespace EVChargeFinder.Data.Seeding
{
    using DbModels;
    using CarBrands;
    using Microsoft.EntityFrameworkCore;

    public static class CarSpecificationsSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext dbContext)
        {
            HashSet<string> existingKeys = (await dbContext
                    .CarSpecifications
                    .AsNoTracking()
                    .Select(c => new
                    {
                        c.Brand,
                        c.Model,
                        c.Modification,
                        c.ProductionStartYear,
                        c.ProductionEndYear
                    })
                    .ToListAsync())
                .Select(c => CreateKey(
                    c.Brand,
                    c.Model,
                    c.Modification,
                    c.ProductionStartYear,
                    c.ProductionEndYear))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            List<CarSpecifications> specifications = new List<CarSpecifications>();

            specifications.AddRange(TeslaCarSpecificationsSeeder.GetCarSpecifications());
            specifications.AddRange(VolkswagenCarSpecificationsSeeder.GetCarSpecifications());
            specifications.AddRange(BMWCarSpecificationsSeeder.GetCarSpecifications());
            specifications.AddRange(NissanCarSpecificationsSeeder.GetCarSpecifications());
            specifications.AddRange(HyundaiCarSpecificationsSeeder.GetCarSpecifications());
            specifications.AddRange(KiaCarSpecificationsSeeder.GetCarSpecifications());
            specifications.AddRange(FordCarSpecificationsSeeder.GetCarSpecifications());
            specifications.AddRange(PorscheCarSpecificationsSeeder.GetCarSpecifications());
            specifications.AddRange(AudiCarSpecificationsSeeder.GetCarSpecifications());
            specifications.AddRange(MercedesBenzCarSpecificationsSeeder.GetCarSpecifications());
            specifications.AddRange(RenaultCarSpecificationsSeeder.GetCarSpecifications());
            specifications.AddRange(ChevroletCarSpecificationsSeeder.GetCarSpecifications());
            specifications.AddRange(JaguarCarSpecificationsSeeder.GetCarSpecifications());
            specifications.AddRange(VolvoCarSpecificationsSeeder.GetCarSpecifications());
            specifications.AddRange(MiniCarSpecificationsSeeder.GetCarSpecifications());
            specifications.AddRange(OpelCarSpecificationsSeeder.GetCarSpecifications());
            specifications.AddRange(SmartCarSpecificationsSeeder.GetCarSpecifications());
            specifications.AddRange(MitsubishiCarSpecificationsSeeder.GetCarSpecifications());

            CarSpecifications[] newSpecifications = specifications
                .Where(c => existingKeys.Add(CreateKey(
                    c.Brand,
                    c.Model,
                    c.Modification,
                    c.ProductionStartYear,
                    c.ProductionEndYear)))
                .ToArray();

            if (newSpecifications.Length == 0)
            {
                return;
            }

            await dbContext.CarSpecifications.AddRangeAsync(newSpecifications);
            await dbContext.SaveChangesAsync();
        }

        private static string CreateKey(
            string brand,
            string model,
            string modification,
            int productionStartYear,
            int? productionEndYear)
        {
            return $"{brand.Trim()}|{model.Trim()}|{modification.Trim()}|{productionStartYear}|{productionEndYear}";
        }
    }
}
