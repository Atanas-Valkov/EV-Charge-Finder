namespace EVChargeFinder.Data.Seeding.CarBrands
{
    using EVChargeFinder.Data.DbModels;

    public static class JaguarCarSpecificationsSeeder
    {
        public static CarSpecifications[] GetCarSpecifications()
        {
            return
            [
            new CarSpecifications
                {
                    Brand = "Jaguar",
                    Model = "I-Pace",
                    Modification = "EV400",
                    ProductionStartYear = 2018,
                    ProductionEndYear = 2020,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 90.00m,
                    UsableBatteryCapacityKWh = 84.70m,
                    WLTPRangeKm = 470,
                    EstimatedRealRangeKm = 380,
                    AverageConsumptionKWhPer100Km = 22.29m,
                    MaxACChargingKw = 7.40m,
                    MaxDCChargingKw = 104.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 294.00m
                },
                new CarSpecifications
                {
                    Brand = "Jaguar",
                    Model = "I-Pace",
                    Modification = "EV320",
                    ProductionStartYear = 2020,
                    ProductionEndYear = 2021,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 90.00m,
                    UsableBatteryCapacityKWh = 84.70m,
                    WLTPRangeKm = 470,
                    EstimatedRealRangeKm = 380,
                    AverageConsumptionKWhPer100Km = 22.29m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 104.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 235.00m
                },
                new CarSpecifications
                {
                    Brand = "Jaguar",
                    Model = "I-Pace",
                    Modification = "EV400",
                    ProductionStartYear = 2020,
                    ProductionEndYear = 2023,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 90.00m,
                    UsableBatteryCapacityKWh = 84.70m,
                    WLTPRangeKm = 470,
                    EstimatedRealRangeKm = 380,
                    AverageConsumptionKWhPer100Km = 22.29m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 104.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 294.00m
                },
                new CarSpecifications
                {
                    Brand = "Jaguar",
                    Model = "I-Pace",
                    Modification = "EV400",
                    ProductionStartYear = 2023,
                    ProductionEndYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 90.00m,
                    UsableBatteryCapacityKWh = 84.70m,
                    WLTPRangeKm = 470,
                    EstimatedRealRangeKm = 380,
                    AverageConsumptionKWhPer100Km = 22.29m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 104.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 294.00m
                }
            ];
        }
    }
}