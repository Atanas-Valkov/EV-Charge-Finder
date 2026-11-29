namespace EVChargeFinder.Data.Seeding.CarBrands
{
    using EVChargeFinder.Data.DbModels;

    public static class MiniCarSpecificationsSeeder
    {
        public static CarSpecifications[] GetCarSpecifications()
        {
            return
            [
                new CarSpecifications
                {
                    Brand = "Mini",
                    Model = "Mini E",
                    Modification = "35 kWh (2009-2010)",
                    ModelYear = 2009,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 35.00m,
                    UsableBatteryCapacityKWh = 28.00m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 165,
                    AverageConsumptionKWhPer100Km = 16.97m,
                    MaxACChargingKw = 5.00m,
                    MaxDCChargingKw = 0.00m,
                    ACConnectorType = "Type 1",
                    DCConnectorType = "None",
                    Drivetrain = "FWD",
                    MotorPowerKw = 150.00m
                },

                new CarSpecifications
                {
                    Brand = "Mini",
                    Model = "Cooper SE",
                    Modification = "32.6 kWh (2020-2021)",
                    ModelYear = 2020,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 32.60m,
                    UsableBatteryCapacityKWh = 28.90m,
                    WLTPRangeKm = 234,
                    EstimatedRealRangeKm = 180,
                    AverageConsumptionKWhPer100Km = 16.06m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 50.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 135.00m
                },

                new CarSpecifications
                {
                    Brand = "Mini",
                    Model = "Cooper SE",
                    Modification = "32.6 kWh (2021-2022)",
                    ModelYear = 2021,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 32.60m,
                    UsableBatteryCapacityKWh = 28.90m,
                    WLTPRangeKm = 235,
                    EstimatedRealRangeKm = 180,
                    AverageConsumptionKWhPer100Km = 16.06m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 50.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 135.00m
                },

                new CarSpecifications
                {
                    Brand = "Mini",
                    Model = "Cooper SE",
                    Modification = "32.6 kWh (2022-2024)",
                    ModelYear = 2022,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 32.60m,
                    UsableBatteryCapacityKWh = 28.90m,
                    WLTPRangeKm = 234,
                    EstimatedRealRangeKm = 180,
                    AverageConsumptionKWhPer100Km = 16.06m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 50.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 135.00m
                },

                new CarSpecifications
                {
                    Brand = "Mini",
                    Model = "Cooper E",
                    Modification = "40.7 kWh (2024-2026)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 40.70m,
                    UsableBatteryCapacityKWh = 36.60m,
                    WLTPRangeKm = 305,
                    EstimatedRealRangeKm = 250,
                    AverageConsumptionKWhPer100Km = 14.64m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 70.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 135.00m
                },

                new CarSpecifications
                {
                    Brand = "Mini",
                    Model = "Cooper SE",
                    Modification = "54.2 kWh (2024-2026)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 54.20m,
                    UsableBatteryCapacityKWh = 49.20m,
                    WLTPRangeKm = 402,
                    EstimatedRealRangeKm = 330,
                    AverageConsumptionKWhPer100Km = 14.91m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 95.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 160.00m
                },

                new CarSpecifications
                {
                    Brand = "Mini",
                    Model = "Cooper JCW",
                    Modification = "54.2 kWh (2024-2026)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 54.20m,
                    UsableBatteryCapacityKWh = 49.20m,
                    WLTPRangeKm = 371,
                    EstimatedRealRangeKm = 290,
                    AverageConsumptionKWhPer100Km = 16.97m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 95.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 190.00m
                },

                new CarSpecifications
                {
                    Brand = "Mini",
                    Model = "Aceman E",
                    Modification = "42.5 kWh (2024-2026)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 42.50m,
                    UsableBatteryCapacityKWh = 38.50m,
                    WLTPRangeKm = 309,
                    EstimatedRealRangeKm = 230,
                    AverageConsumptionKWhPer100Km = 16.74m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 70.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 135.00m
                },

                new CarSpecifications
                {
                    Brand = "Mini",
                    Model = "Aceman SE",
                    Modification = "54.2 kWh (2024-2026)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 54.20m,
                    UsableBatteryCapacityKWh = 49.20m,
                    WLTPRangeKm = 405,
                    EstimatedRealRangeKm = 290,
                    AverageConsumptionKWhPer100Km = 16.97m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 95.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 160.00m
                },

                new CarSpecifications
                {
                    Brand = "Mini",
                    Model = "Aceman JCW",
                    Modification = "54.2 kWh (2024-2026)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 54.20m,
                    UsableBatteryCapacityKWh = 49.20m,
                    WLTPRangeKm = 355,
                    EstimatedRealRangeKm = 280,
                    AverageConsumptionKWhPer100Km = 17.57m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 95.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 190.00m
                },

                new CarSpecifications
                {
                    Brand = "Mini",
                    Model = "Countryman E",
                    Modification = "66.5 kWh (MY24-25)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 66.50m,
                    UsableBatteryCapacityKWh = 64.70m,
                    WLTPRangeKm = 462,
                    EstimatedRealRangeKm = 380,
                    AverageConsumptionKWhPer100Km = 17.03m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 130.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 150.00m
                },

                new CarSpecifications
                {
                    Brand = "Mini",
                    Model = "Countryman SE ALL4",
                    Modification = "66.5 kWh (MY24-25)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 66.50m,
                    UsableBatteryCapacityKWh = 64.70m,
                    WLTPRangeKm = 432,
                    EstimatedRealRangeKm = 365,
                    AverageConsumptionKWhPer100Km = 17.73m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 130.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 230.00m
                },

                new CarSpecifications
                {
                    Brand = "Mini",
                    Model = "Countryman E",
                    Modification = "66.5 kWh (MY26)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 66.50m,
                    UsableBatteryCapacityKWh = 65.20m,
                    WLTPRangeKm = 477,
                    EstimatedRealRangeKm = 390,
                    AverageConsumptionKWhPer100Km = 16.72m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 130.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 150.00m
                },

                new CarSpecifications
                {
                    Brand = "Mini",
                    Model = "Countryman SE ALL4",
                    Modification = "66.5 kWh (MY26)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 66.50m,
                    UsableBatteryCapacityKWh = 65.20m,
                    WLTPRangeKm = 449,
                    EstimatedRealRangeKm = 380,
                    AverageConsumptionKWhPer100Km = 17.16m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 130.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 230.00m
                }
            ];
        }
    }
}
