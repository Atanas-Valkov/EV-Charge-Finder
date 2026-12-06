using EVChargeFinder.GCommon;

namespace EVChargeFinder.Data.DbModels
{
    using System.ComponentModel.DataAnnotations;
    using Microsoft.EntityFrameworkCore;
    using static EntityValidation.CarSpecifications;
    

    public class CarSpecifications
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(BrandMaxLength)]
        public string Brand { get; set; } = null!;

        [Required]
        [MaxLength(ModelMaxLength)]
        public string Model { get; set; } = null!;

        [Required]
        [MaxLength(ModificationMaxLength)]
        public string Modification { get; set; } = null!;

        public int ProductionStartYear { get; set; }

        public int? ProductionEndYear { get; set; }

        [MaxLength(BatteryTypeMaxLength)]
        public string? BatteryType { get; set; }

        [MaxLength(BatteryChemistryMaxLength)]
        public string? BatteryChemistry { get; set; }

        [Precision(8, 2)]
        public decimal? BatteryCapacityKWh { get; set; }

        [Precision(8, 2)]
        public decimal? UsableBatteryCapacityKWh { get; set; }

        public int? WLTPRangeKm { get; set; }

        public int? EstimatedRealRangeKm { get; set; }

        [Precision(8, 2)]
        public decimal? AverageConsumptionKWhPer100Km { get; set; }

        [Precision(8, 2)]
        public decimal? MaxACChargingKw { get; set; }

        [Precision(8, 2)]
        public decimal? MaxDCChargingKw { get; set; }

        [MaxLength(ACConnectorTypeMaxLength)]
        public string? ACConnectorType { get; set; }

        [MaxLength(DCConnectorTypeMaxLength)]
        public string? DCConnectorType { get; set; }

        [MaxLength(DrivetrainMaxLength)]
        public string? Drivetrain { get; set; }

        [Precision(8, 2)]
        public decimal? MotorPowerKw { get; set; }
    }
}