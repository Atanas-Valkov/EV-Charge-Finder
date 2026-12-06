namespace EVChargeFinder.ViewModels.Cars
{
    public class CarsDetailsViewModel
    {
        public int Id { get; set; }

        public string Brand { get; set; } = null!;

        public string Model { get; set; } = null!;

        public string Modification { get; set; } = null!;

        public int ProductionStartYear { get; set; }

        public int? ProductionEndYear { get; set; }

        public int Year { get; set; }

        public string? Nickname { get; set; }

        public string? BatteryType { get; set; }

        public string? BatteryChemistry { get; set; }

        public decimal? BatteryCapacityKWh { get; set; }

        public decimal? UsableBatteryCapacityKWh { get; set; }

        public int? WLTPRangeKm { get; set; }

        public int? EstimatedRealRangeKm { get; set; }

        public decimal? AverageConsumptionKWhPer100Km { get; set; }

        public decimal? MaxACChargingKw { get; set; }

        public decimal? MaxDCChargingKw { get; set; }

        public string? ACConnectorType { get; set; }

        public string? DCConnectorType { get; set; }

        public string? Drivetrain { get; set; }

        public decimal? MotorPowerKw { get; set; }
    }
}