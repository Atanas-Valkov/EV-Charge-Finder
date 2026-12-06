namespace EVChargeFinder.ViewModels.Cars
{
    public class CarsModificationSelectViewModel
    {
        public int CarSpecificationId { get; set; }

        public string Modification { get; set; } = null!;

        public int ProductionStartYear { get; set; }

        public int? ProductionEndYear { get; set; }
    }
}