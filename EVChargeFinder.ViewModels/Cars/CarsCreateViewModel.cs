namespace EVChargeFinder.ViewModels.Cars
{
    using InputModels;

    public class CarsCreateViewModel
    {
        public CarsCreateInputModel InputModel { get; set; } = null!;

        public IReadOnlyList<string> Brands { get; set; } = new List<string>();
    }
}