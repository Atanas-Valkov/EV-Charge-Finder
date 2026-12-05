namespace EVChargeFinder.ViewModels.Cars
{
    public class CarsModificationSelectViewModel
    {
        public int CarSpecificationId { get; set; }

        public string Modification { get; set; } = null!;

        public int ModelYear { get; set; }
    }
}