namespace EVChargeFinder.Data.Seeding
{
    using EVChargeFinder.Data.DbModels;
    using EVChargeFinder.Data.Seeding.CarBrands;
    using Microsoft.EntityFrameworkCore;

    public static class CarSpecificationsSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext dbContext)
        {
            var existingSpecifications = await dbContext
                .CarSpecifications
                .AsNoTracking()
                .Select(c => new
                {
                    c.Brand,
                    c.Model,
                    c.Modification,
                    c.ModelYear
                })
                .ToListAsync();

            HashSet<string> existingKeys = existingSpecifications
                .Select(c => CreateKey(
                    c.Brand,
                    c.Model,
                    c.Modification,
                    c.ModelYear))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            List<CarSpecifications> specifications = new List<CarSpecifications>();

            specifications.AddRange(TeslaCarSpecificationsSeeder.GetCarSpecifications());

            CarSpecifications[] newSpecifications = specifications
                .Where(c => existingKeys.Add(CreateKey(
                    c.Brand,
                    c.Model,
                    c.Modification,
                    c.ModelYear)))
                .ToArray();

            if (newSpecifications.Length == 0)
            {
                return;
            }

            await dbContext.CarSpecifications.AddRangeAsync(newSpecifications);
            await dbContext.SaveChangesAsync();
        }

        private static string CreateKey( string brand, string model, string modification, int modelYear)
        {
            return $"{brand.Trim()}|{model.Trim()}|{modification.Trim()}|{modelYear}";
        }
    }
}