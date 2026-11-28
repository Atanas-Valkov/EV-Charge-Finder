namespace EVChargeFinder.Data.Seeding.CarBrands
{
    using EVChargeFinder.Data.DbModels;

    public static class FordCarSpecificationsSeeder
    {
        public static CarSpecifications[] GetCarSpecifications()
        {
            return
            [
                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Mustang Mach-E",
                    Modification = "SR RWD (MY21)",
                    ModelYear = 2021,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 75.70m,
                    UsableBatteryCapacityKWh = 68.00m,
                    WLTPRangeKm = 440,
                    EstimatedRealRangeKm = 365,
                    AverageConsumptionKWhPer100Km = 18.63m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 109.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 198.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Mustang Mach-E",
                    Modification = "ER RWD (MY21)",
                    ModelYear = 2021,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 98.70m,
                    UsableBatteryCapacityKWh = 88.00m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 465,
                    AverageConsumptionKWhPer100Km = 18.92m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 107.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 216.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Mustang Mach-E",
                    Modification = "SR AWD (MY21)",
                    ModelYear = 2021,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 75.70m,
                    UsableBatteryCapacityKWh = 68.00m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 335,
                    AverageConsumptionKWhPer100Km = 20.30m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 109.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 198.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Mustang Mach-E",
                    Modification = "ER AWD (MY21)",
                    ModelYear = 2021,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 98.70m,
                    UsableBatteryCapacityKWh = 88.00m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 430,
                    AverageConsumptionKWhPer100Km = 20.47m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 107.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 258.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Mustang Mach-E",
                    Modification = "GT (MY21)",
                    ModelYear = 2021,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 98.70m,
                    UsableBatteryCapacityKWh = 88.00m,
                    WLTPRangeKm = 500,
                    EstimatedRealRangeKm = 410,
                    AverageConsumptionKWhPer100Km = 21.46m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 107.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 358.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Mustang Mach-E",
                    Modification = "SR RWD (MY22)",
                    ModelYear = 2022,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 75.70m,
                    UsableBatteryCapacityKWh = 70.00m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 375,
                    AverageConsumptionKWhPer100Km = 18.67m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 109.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 198.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Mustang Mach-E",
                    Modification = "ER RWD (MY22)",
                    ModelYear = 2022,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 98.70m,
                    UsableBatteryCapacityKWh = 91.00m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 480,
                    AverageConsumptionKWhPer100Km = 18.96m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 107.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 216.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Mustang Mach-E",
                    Modification = "SR AWD (MY22)",
                    ModelYear = 2022,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 75.70m,
                    UsableBatteryCapacityKWh = 70.00m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 345,
                    AverageConsumptionKWhPer100Km = 20.29m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 109.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 198.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Mustang Mach-E",
                    Modification = "ER AWD (MY22)",
                    ModelYear = 2022,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 98.70m,
                    UsableBatteryCapacityKWh = 91.00m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 440,
                    AverageConsumptionKWhPer100Km = 20.68m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 107.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 258.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Mustang Mach-E",
                    Modification = "GT (MY22)",
                    ModelYear = 2022,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 98.70m,
                    UsableBatteryCapacityKWh = 91.00m,
                    WLTPRangeKm = 500,
                    EstimatedRealRangeKm = 425,
                    AverageConsumptionKWhPer100Km = 21.41m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 107.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 358.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Mustang Mach-E",
                    Modification = "SR RWD (MY23)",
                    ModelYear = 2022,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 75.70m,
                    UsableBatteryCapacityKWh = 70.00m,
                    WLTPRangeKm = 440,
                    EstimatedRealRangeKm = 375,
                    AverageConsumptionKWhPer100Km = 18.67m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 109.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 198.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Mustang Mach-E",
                    Modification = "ER RWD (MY23)",
                    ModelYear = 2022,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 98.70m,
                    UsableBatteryCapacityKWh = 91.00m,
                    WLTPRangeKm = 600,
                    EstimatedRealRangeKm = 480,
                    AverageConsumptionKWhPer100Km = 18.96m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 107.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 216.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Mustang Mach-E",
                    Modification = "SR AWD (MY23)",
                    ModelYear = 2022,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 75.70m,
                    UsableBatteryCapacityKWh = 70.00m,
                    WLTPRangeKm = 400,
                    EstimatedRealRangeKm = 345,
                    AverageConsumptionKWhPer100Km = 20.29m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 109.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 198.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Mustang Mach-E",
                    Modification = "ER AWD (MY23)",
                    ModelYear = 2022,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 98.70m,
                    UsableBatteryCapacityKWh = 91.00m,
                    WLTPRangeKm = 550,
                    EstimatedRealRangeKm = 440,
                    AverageConsumptionKWhPer100Km = 20.68m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 107.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 258.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Mustang Mach-E",
                    Modification = "GT (MY23)",
                    ModelYear = 2022,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 98.70m,
                    UsableBatteryCapacityKWh = 91.00m,
                    WLTPRangeKm = 490,
                    EstimatedRealRangeKm = 425,
                    AverageConsumptionKWhPer100Km = 21.41m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 107.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 358.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Mustang Mach-E",
                    Modification = "SR AWD (MY24)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "LFP",
                    BatteryCapacityKWh = 78.00m,
                    UsableBatteryCapacityKWh = 72.60m,
                    WLTPRangeKm = 435,
                    EstimatedRealRangeKm = 355,
                    AverageConsumptionKWhPer100Km = 20.45m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 150.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 242.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Mustang Mach-E",
                    Modification = "SR RWD (MY24)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "LFP",
                    BatteryCapacityKWh = 78.00m,
                    UsableBatteryCapacityKWh = 72.60m,
                    WLTPRangeKm = 470,
                    EstimatedRealRangeKm = 385,
                    AverageConsumptionKWhPer100Km = 18.86m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 150.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 197.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Mustang Mach-E",
                    Modification = "ER RWD (MY24)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 98.70m,
                    UsableBatteryCapacityKWh = 91.00m,
                    WLTPRangeKm = 600,
                    EstimatedRealRangeKm = 480,
                    AverageConsumptionKWhPer100Km = 18.96m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 150.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 216.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Mustang Mach-E",
                    Modification = "ER AWD (MY24)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 98.70m,
                    UsableBatteryCapacityKWh = 91.00m,
                    WLTPRangeKm = 550,
                    EstimatedRealRangeKm = 445,
                    AverageConsumptionKWhPer100Km = 20.45m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 150.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 272.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Mustang Mach-E",
                    Modification = "Rally (MY24)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 98.70m,
                    UsableBatteryCapacityKWh = 91.00m,
                    WLTPRangeKm = 510,
                    EstimatedRealRangeKm = 410,
                    AverageConsumptionKWhPer100Km = 22.20m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 150.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 358.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Mustang Mach-E",
                    Modification = "GT (MY24)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 98.70m,
                    UsableBatteryCapacityKWh = 91.00m,
                    WLTPRangeKm = 515,
                    EstimatedRealRangeKm = 425,
                    AverageConsumptionKWhPer100Km = 21.41m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 150.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 358.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Mustang Mach-E",
                    Modification = "SR RWD (MY25)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "LFP",
                    BatteryCapacityKWh = 78.00m,
                    UsableBatteryCapacityKWh = 72.60m,
                    WLTPRangeKm = 470,
                    EstimatedRealRangeKm = 380,
                    AverageConsumptionKWhPer100Km = 19.11m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 150.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 197.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Mustang Mach-E",
                    Modification = "ER RWD (MY25)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 98.70m,
                    UsableBatteryCapacityKWh = 88.00m,
                    WLTPRangeKm = 615,
                    EstimatedRealRangeKm = 475,
                    AverageConsumptionKWhPer100Km = 18.53m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 150.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 203.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Mustang Mach-E",
                    Modification = "ER AWD (MY25)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 98.70m,
                    UsableBatteryCapacityKWh = 88.00m,
                    WLTPRangeKm = 555,
                    EstimatedRealRangeKm = 435,
                    AverageConsumptionKWhPer100Km = 20.23m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 150.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 276.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Mustang Mach-E",
                    Modification = "GT (MY25)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 98.70m,
                    UsableBatteryCapacityKWh = 91.00m,
                    WLTPRangeKm = 515,
                    EstimatedRealRangeKm = 435,
                    AverageConsumptionKWhPer100Km = 20.92m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 150.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 358.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Mustang Mach-E",
                    Modification = "Rally (MY25)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 98.70m,
                    UsableBatteryCapacityKWh = 91.00m,
                    WLTPRangeKm = 510,
                    EstimatedRealRangeKm = 415,
                    AverageConsumptionKWhPer100Km = 21.93m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 150.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 358.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Explorer",
                    Modification = "Standard Range RWD (MY24-25)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 55.00m,
                    UsableBatteryCapacityKWh = 52.00m,
                    WLTPRangeKm = 380,
                    EstimatedRealRangeKm = 305,
                    AverageConsumptionKWhPer100Km = 17.05m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 145.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 125.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Explorer",
                    Modification = "Extended Range RWD (MY24-25)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 82.00m,
                    UsableBatteryCapacityKWh = 77.00m,
                    WLTPRangeKm = 602,
                    EstimatedRealRangeKm = 435,
                    AverageConsumptionKWhPer100Km = 17.70m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 135.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 210.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Explorer",
                    Modification = "Extended Range AWD (MY24-25)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 84.00m,
                    UsableBatteryCapacityKWh = 79.00m,
                    WLTPRangeKm = 566,
                    EstimatedRealRangeKm = 440,
                    AverageConsumptionKWhPer100Km = 17.95m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 185.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 250.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Explorer",
                    Modification = "Standard Range RWD (MY26)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "LFP",
                    BatteryCapacityKWh = 61.00m,
                    UsableBatteryCapacityKWh = 58.00m,
                    WLTPRangeKm = 444,
                    EstimatedRealRangeKm = 335,
                    AverageConsumptionKWhPer100Km = 17.31m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 105.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 140.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Explorer",
                    Modification = "Extended Range RWD (MY26)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 84.00m,
                    UsableBatteryCapacityKWh = 79.00m,
                    WLTPRangeKm = 602,
                    EstimatedRealRangeKm = 450,
                    AverageConsumptionKWhPer100Km = 17.56m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 183.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 210.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Explorer",
                    Modification = "Extended Range AWD (MY26)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 82.00m,
                    UsableBatteryCapacityKWh = 77.00m,
                    WLTPRangeKm = 553,
                    EstimatedRealRangeKm = 430,
                    AverageConsumptionKWhPer100Km = 17.91m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 185.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 250.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Explorer",
                    Modification = "Standard Range RWD (MY27)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "LFP",
                    BatteryCapacityKWh = 61.00m,
                    UsableBatteryCapacityKWh = 58.00m,
                    WLTPRangeKm = 444,
                    EstimatedRealRangeKm = 335,
                    AverageConsumptionKWhPer100Km = 17.31m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 105.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 140.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Explorer",
                    Modification = "Extended Range RWD (MY27)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 84.00m,
                    UsableBatteryCapacityKWh = 79.00m,
                    WLTPRangeKm = 602,
                    EstimatedRealRangeKm = 450,
                    AverageConsumptionKWhPer100Km = 17.56m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 183.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 210.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Explorer",
                    Modification = "Extended Range AWD (MY27)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 82.00m,
                    UsableBatteryCapacityKWh = 77.00m,
                    WLTPRangeKm = 553,
                    EstimatedRealRangeKm = 430,
                    AverageConsumptionKWhPer100Km = 17.91m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 185.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 250.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Capri",
                    Modification = "Standard Range RWD (MY27)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "LFP",
                    BatteryCapacityKWh = 61.00m,
                    UsableBatteryCapacityKWh = 58.00m,
                    WLTPRangeKm = 464,
                    EstimatedRealRangeKm = 350,
                    AverageConsumptionKWhPer100Km = 16.57m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 105.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 140.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Capri",
                    Modification = "Extended Range RWD (MY27)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 84.00m,
                    UsableBatteryCapacityKWh = 79.00m,
                    WLTPRangeKm = 627,
                    EstimatedRealRangeKm = 470,
                    AverageConsumptionKWhPer100Km = 16.81m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 183.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 210.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Capri",
                    Modification = "Extended Range AWD (MY27)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 82.00m,
                    UsableBatteryCapacityKWh = 77.00m,
                    WLTPRangeKm = 592,
                    EstimatedRealRangeKm = 445,
                    AverageConsumptionKWhPer100Km = 17.30m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 185.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 250.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Puma Gen-E",
                    Modification = "MY24-25 (2024-2026)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 53.00m,
                    UsableBatteryCapacityKWh = 43.60m,
                    WLTPRangeKm = 376,
                    EstimatedRealRangeKm = 275,
                    AverageConsumptionKWhPer100Km = 15.85m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 100.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 124.00m
                },

                new CarSpecifications
                {
                    Brand = "Ford",
                    Model = "Puma Gen-E",
                    Modification = "MY26 (2026)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 53.00m,
                    UsableBatteryCapacityKWh = 46.80m,
                    WLTPRangeKm = 419,
                    EstimatedRealRangeKm = 300,
                    AverageConsumptionKWhPer100Km = 15.60m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 100.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 124.00m
                }
            ];
        }
    }
}
