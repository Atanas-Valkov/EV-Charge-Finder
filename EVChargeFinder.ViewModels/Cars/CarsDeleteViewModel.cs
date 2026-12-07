namespace EVChargeFinder.ViewModels.Cars
{
    public class CarsDeleteViewModel
    {
        public int Id { get; set; }

        public string Brand { get; set; } = null!;

        public string Model { get; set; } = null!;

        public string Modification { get; set; } = null!;

        public int Year { get; set; }

        public string? Nickname { get; set; }
    }
}