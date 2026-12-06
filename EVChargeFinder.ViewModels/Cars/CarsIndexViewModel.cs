namespace EVChargeFinder.ViewModels.Cars
{
    public class CarsIndexViewModel
    {
        public IReadOnlyList<CarsIndexItemViewModel> Cars { get; set; } = new List<CarsIndexItemViewModel>();
    }
}