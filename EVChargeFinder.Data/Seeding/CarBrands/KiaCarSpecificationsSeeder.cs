namespace EVChargeFinder.Data.Seeding.CarBrands
{
    using EVChargeFinder.Data.DbModels;

    public static class KiaCarSpecificationsSeeder
    {
        public static CarSpecifications[] GetCarSpecifications()
        {
            return
            [
                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "Soul EV",
                    Modification = "27 kWh (2014-2017)",
                    ModelYear = 2014,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 30.50m,
                    UsableBatteryCapacityKWh = 27.00m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 155,
                    AverageConsumptionKWhPer100Km = 17.42m,
                    MaxACChargingKw = 3.60m,
                    MaxDCChargingKw = 50.00m,
                    ACConnectorType = "Type 1",
                    DCConnectorType = "CHAdeMO",
                    Drivetrain = "FWD",
                    MotorPowerKw = 81.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "Soul EV",
                    Modification = "30 kWh (2017-2019)",
                    ModelYear = 2017,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 33.00m,
                    UsableBatteryCapacityKWh = 30.00m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 170,
                    AverageConsumptionKWhPer100Km = 17.65m,
                    MaxACChargingKw = 6.60m,
                    MaxDCChargingKw = 50.00m,
                    ACConnectorType = "Type 1",
                    DCConnectorType = "CHAdeMO",
                    Drivetrain = "FWD",
                    MotorPowerKw = 81.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "e-Soul",
                    Modification = "39 kWh (2019-2020)",
                    ModelYear = 2019,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 42.00m,
                    UsableBatteryCapacityKWh = 39.20m,
                    WLTPRangeKm = 277,
                    EstimatedRealRangeKm = 230,
                    AverageConsumptionKWhPer100Km = 17.04m,
                    MaxACChargingKw = 7.20m,
                    MaxDCChargingKw = 44.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 100.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "e-Soul",
                    Modification = "39 kWh (2020-2022)",
                    ModelYear = 2020,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 42.00m,
                    UsableBatteryCapacityKWh = 39.20m,
                    WLTPRangeKm = 276,
                    EstimatedRealRangeKm = 230,
                    AverageConsumptionKWhPer100Km = 17.04m,
                    MaxACChargingKw = 7.20m,
                    MaxDCChargingKw = 44.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 100.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "e-Soul",
                    Modification = "64 kWh (2019-2020)",
                    ModelYear = 2019,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC622",
                    BatteryCapacityKWh = 67.50m,
                    UsableBatteryCapacityKWh = 64.00m,
                    WLTPRangeKm = 452,
                    EstimatedRealRangeKm = 370,
                    AverageConsumptionKWhPer100Km = 17.30m,
                    MaxACChargingKw = 7.20m,
                    MaxDCChargingKw = 77.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 150.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "e-Soul",
                    Modification = "64 kWh (2020-2022)",
                    ModelYear = 2020,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC622",
                    BatteryCapacityKWh = 67.50m,
                    UsableBatteryCapacityKWh = 64.00m,
                    WLTPRangeKm = 452,
                    EstimatedRealRangeKm = 370,
                    AverageConsumptionKWhPer100Km = 17.30m,
                    MaxACChargingKw = 7.20m,
                    MaxDCChargingKw = 77.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 150.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "e-Soul",
                    Modification = "64 kWh (2022-2024)",
                    ModelYear = 2022,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC622",
                    BatteryCapacityKWh = 67.50m,
                    UsableBatteryCapacityKWh = 64.00m,
                    WLTPRangeKm = 452,
                    EstimatedRealRangeKm = 370,
                    AverageConsumptionKWhPer100Km = 17.30m,
                    MaxACChargingKw = 7.20m,
                    MaxDCChargingKw = 77.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 150.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "e-Niro",
                    Modification = "39 kWh (2019-2020)",
                    ModelYear = 2019,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 42.00m,
                    UsableBatteryCapacityKWh = 39.20m,
                    WLTPRangeKm = 289,
                    EstimatedRealRangeKm = 235,
                    AverageConsumptionKWhPer100Km = 16.68m,
                    MaxACChargingKw = 7.20m,
                    MaxDCChargingKw = 44.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 100.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "e-Niro",
                    Modification = "39 kWh (2020)",
                    ModelYear = 2020,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 42.00m,
                    UsableBatteryCapacityKWh = 39.20m,
                    WLTPRangeKm = 289,
                    EstimatedRealRangeKm = 235,
                    AverageConsumptionKWhPer100Km = 16.68m,
                    MaxACChargingKw = 7.20m,
                    MaxDCChargingKw = 44.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 100.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "e-Niro",
                    Modification = "39 kWh (2020-2022)",
                    ModelYear = 2020,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 42.00m,
                    UsableBatteryCapacityKWh = 39.20m,
                    WLTPRangeKm = 289,
                    EstimatedRealRangeKm = 235,
                    AverageConsumptionKWhPer100Km = 16.68m,
                    MaxACChargingKw = 7.20m,
                    MaxDCChargingKw = 44.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 100.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "e-Niro",
                    Modification = "64 kWh (2018-2020)",
                    ModelYear = 2018,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC622",
                    BatteryCapacityKWh = 67.50m,
                    UsableBatteryCapacityKWh = 64.00m,
                    WLTPRangeKm = 455,
                    EstimatedRealRangeKm = 375,
                    AverageConsumptionKWhPer100Km = 17.07m,
                    MaxACChargingKw = 7.20m,
                    MaxDCChargingKw = 77.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 150.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "e-Niro",
                    Modification = "64 kWh (2020)",
                    ModelYear = 2020,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC622",
                    BatteryCapacityKWh = 67.50m,
                    UsableBatteryCapacityKWh = 64.00m,
                    WLTPRangeKm = 455,
                    EstimatedRealRangeKm = 375,
                    AverageConsumptionKWhPer100Km = 17.07m,
                    MaxACChargingKw = 7.20m,
                    MaxDCChargingKw = 77.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 150.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "e-Niro",
                    Modification = "64 kWh (2020-2022)",
                    ModelYear = 2020,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC622",
                    BatteryCapacityKWh = 67.50m,
                    UsableBatteryCapacityKWh = 64.00m,
                    WLTPRangeKm = 455,
                    EstimatedRealRangeKm = 375,
                    AverageConsumptionKWhPer100Km = 17.07m,
                    MaxACChargingKw = 7.20m,
                    MaxDCChargingKw = 77.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 150.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "Niro EV",
                    Modification = "64.8 kWh (2022-2025)",
                    ModelYear = 2022,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "Unknown",
                    BatteryCapacityKWh = 68.00m,
                    UsableBatteryCapacityKWh = 64.80m,
                    WLTPRangeKm = 460,
                    EstimatedRealRangeKm = 385,
                    AverageConsumptionKWhPer100Km = 16.83m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 94.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 150.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV6",
                    Modification = "Standard Range 58 kWh RWD (2021-2024)",
                    ModelYear = 2021,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 58.00m,
                    UsableBatteryCapacityKWh = 54.00m,
                    WLTPRangeKm = 394,
                    EstimatedRealRangeKm = 305,
                    AverageConsumptionKWhPer100Km = 17.70m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 175.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 125.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV6",
                    Modification = "Long Range 77.4 kWh RWD (2021-2024)",
                    ModelYear = 2021,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 77.40m,
                    UsableBatteryCapacityKWh = 74.00m,
                    WLTPRangeKm = 528,
                    EstimatedRealRangeKm = 410,
                    AverageConsumptionKWhPer100Km = 18.05m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 233.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 168.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV6",
                    Modification = "Long Range 77.4 kWh AWD (2021-2024)",
                    ModelYear = 2021,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 77.40m,
                    UsableBatteryCapacityKWh = 74.00m,
                    WLTPRangeKm = 506,
                    EstimatedRealRangeKm = 400,
                    AverageConsumptionKWhPer100Km = 18.50m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 233.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 239.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV6",
                    Modification = "GT 77.4 kWh AWD (2022-2024)",
                    ModelYear = 2022,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 77.40m,
                    UsableBatteryCapacityKWh = 74.00m,
                    WLTPRangeKm = 424,
                    EstimatedRealRangeKm = 360,
                    AverageConsumptionKWhPer100Km = 20.56m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 233.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 430.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV6",
                    Modification = "Standard Range 63 kWh RWD (2024-2026)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 63.00m,
                    UsableBatteryCapacityKWh = 60.00m,
                    WLTPRangeKm = 428,
                    EstimatedRealRangeKm = 345,
                    AverageConsumptionKWhPer100Km = 17.39m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 195.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 125.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV6",
                    Modification = "Long Range 84 kWh RWD (2024-2026)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 84.00m,
                    UsableBatteryCapacityKWh = 80.00m,
                    WLTPRangeKm = 582,
                    EstimatedRealRangeKm = 455,
                    AverageConsumptionKWhPer100Km = 17.58m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 263.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 168.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV6",
                    Modification = "Long Range 84 kWh AWD (2024-2026)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 84.00m,
                    UsableBatteryCapacityKWh = 80.00m,
                    WLTPRangeKm = 546,
                    EstimatedRealRangeKm = 440,
                    AverageConsumptionKWhPer100Km = 18.18m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 263.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 239.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV6",
                    Modification = "GT 84 kWh AWD (2025-2026)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 84.00m,
                    UsableBatteryCapacityKWh = 80.00m,
                    WLTPRangeKm = 450,
                    EstimatedRealRangeKm = 395,
                    AverageConsumptionKWhPer100Km = 20.25m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 263.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 478.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV3",
                    Modification = "Standard Range 58.3 kWh (MY25-26)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 58.30m,
                    UsableBatteryCapacityKWh = 55.00m,
                    WLTPRangeKm = 436,
                    EstimatedRealRangeKm = 325,
                    AverageConsumptionKWhPer100Km = 16.92m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 100.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 150.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV3",
                    Modification = "Long Range 81.4 kWh (MY25-26)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 81.40m,
                    UsableBatteryCapacityKWh = 78.00m,
                    WLTPRangeKm = 605,
                    EstimatedRealRangeKm = 455,
                    AverageConsumptionKWhPer100Km = 17.14m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 135.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 150.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV3",
                    Modification = "Standard Range 58.3 kWh (MY27)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 58.30m,
                    UsableBatteryCapacityKWh = 55.00m,
                    WLTPRangeKm = 436,
                    EstimatedRealRangeKm = 325,
                    AverageConsumptionKWhPer100Km = 16.92m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 100.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 150.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV3",
                    Modification = "Long Range 81.4 kWh (MY27)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 81.40m,
                    UsableBatteryCapacityKWh = 78.00m,
                    WLTPRangeKm = 605,
                    EstimatedRealRangeKm = 455,
                    AverageConsumptionKWhPer100Km = 17.14m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 135.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 150.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV3",
                    Modification = "Long Range 81.4 kWh AWD (MY27)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 81.40m,
                    UsableBatteryCapacityKWh = 78.00m,
                    WLTPRangeKm = 572,
                    EstimatedRealRangeKm = 440,
                    AverageConsumptionKWhPer100Km = 17.73m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 135.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 195.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV3",
                    Modification = "GT 81.4 kWh AWD (MY27)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 81.40m,
                    UsableBatteryCapacityKWh = 78.00m,
                    WLTPRangeKm = 538,
                    EstimatedRealRangeKm = 430,
                    AverageConsumptionKWhPer100Km = 18.14m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 135.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 215.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV4",
                    Modification = "Fastback 58.3 kWh (MY26)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 58.30m,
                    UsableBatteryCapacityKWh = 55.00m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 365,
                    AverageConsumptionKWhPer100Km = 15.07m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 100.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 150.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV4",
                    Modification = "Fastback 81.4 kWh (MY26)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 81.40m,
                    UsableBatteryCapacityKWh = 78.00m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 510,
                    AverageConsumptionKWhPer100Km = 15.29m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 135.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 150.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV4",
                    Modification = "Hatchback 58.3 kWh (MY26)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 58.30m,
                    UsableBatteryCapacityKWh = 55.00m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 360,
                    AverageConsumptionKWhPer100Km = 15.28m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 100.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 150.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV4",
                    Modification = "Hatchback 81.4 kWh (MY26)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 81.40m,
                    UsableBatteryCapacityKWh = 78.00m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 505,
                    AverageConsumptionKWhPer100Km = 15.45m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 135.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 150.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV4",
                    Modification = "Hatchback 58.3 kWh (MY27)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 58.30m,
                    UsableBatteryCapacityKWh = 55.00m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 360,
                    AverageConsumptionKWhPer100Km = 15.28m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 100.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 150.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV4",
                    Modification = "Hatchback 81.4 kWh (MY27)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 81.40m,
                    UsableBatteryCapacityKWh = 78.00m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 505,
                    AverageConsumptionKWhPer100Km = 15.45m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 135.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 150.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV4",
                    Modification = "Hatchback 81.4 kWh AWD (MY27)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 81.40m,
                    UsableBatteryCapacityKWh = 78.00m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 490,
                    AverageConsumptionKWhPer100Km = 15.92m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 135.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 195.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV4",
                    Modification = "Hatchback 81.4 kWh GT (MY27)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 81.40m,
                    UsableBatteryCapacityKWh = 78.00m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 430,
                    AverageConsumptionKWhPer100Km = 18.14m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 135.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 215.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV5",
                    Modification = "81.4 kWh FWD (MY26-27)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 81.40m,
                    UsableBatteryCapacityKWh = 78.00m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 410,
                    AverageConsumptionKWhPer100Km = 19.02m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 150.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 160.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV5",
                    Modification = "81.4 kWh AWD (MY26-27)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 81.40m,
                    UsableBatteryCapacityKWh = 78.00m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 400,
                    AverageConsumptionKWhPer100Km = 19.50m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 150.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 195.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV5",
                    Modification = "81.4 kWh GT (MY26-27)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 81.40m,
                    UsableBatteryCapacityKWh = 78.00m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 375,
                    AverageConsumptionKWhPer100Km = 20.80m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 150.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 225.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV9",
                    Modification = "76.1 kWh RWD (MY25-27)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 76.10m,
                    UsableBatteryCapacityKWh = 73.00m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 350,
                    AverageConsumptionKWhPer100Km = 20.86m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 210.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 160.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV9",
                    Modification = "99.8 kWh RWD (MY24-27)",
                    ModelYear = 2023,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 99.80m,
                    UsableBatteryCapacityKWh = 96.00m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 450,
                    AverageConsumptionKWhPer100Km = 21.33m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 209.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 150.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV9",
                    Modification = "99.8 kWh AWD GT-Line (MY24-27)",
                    ModelYear = 2023,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 99.80m,
                    UsableBatteryCapacityKWh = 96.00m,
                    WLTPRangeKm = 522,
                    EstimatedRealRangeKm = 425,
                    AverageConsumptionKWhPer100Km = 22.59m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 209.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 283.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV9",
                    Modification = "99.8 kWh AWD GT (MY25-27)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 99.80m,
                    UsableBatteryCapacityKWh = 96.00m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 410,
                    AverageConsumptionKWhPer100Km = 23.41m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 206.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 374.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "PV5 Passenger",
                    Modification = "51.5 kWh 5-seat (MY26-27)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 51.50m,
                    UsableBatteryCapacityKWh = 48.00m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 245,
                    AverageConsumptionKWhPer100Km = 19.59m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 150.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 89.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "PV5 Passenger",
                    Modification = "71.2 kWh 5-seat (MY26-27)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 71.20m,
                    UsableBatteryCapacityKWh = 67.00m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 340,
                    AverageConsumptionKWhPer100Km = 19.71m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 150.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 120.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "PV5 Passenger",
                    Modification = "51.5 kWh 7-seat (MY27)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 51.50m,
                    UsableBatteryCapacityKWh = 48.00m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 245,
                    AverageConsumptionKWhPer100Km = 19.59m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 150.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 89.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "PV5 Passenger",
                    Modification = "71.2 kWh 7-seat (MY27)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 71.20m,
                    UsableBatteryCapacityKWh = 67.00m,
                    WLTPRangeKm = 397,
                    EstimatedRealRangeKm = 335,
                    AverageConsumptionKWhPer100Km = 20.00m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 150.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 120.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV2",
                    Modification = "42.2 kWh (MY27)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "LFP",
                    BatteryCapacityKWh = 42.20m,
                    UsableBatteryCapacityKWh = 41.00m,
                    WLTPRangeKm = 317,
                    EstimatedRealRangeKm = 255,
                    AverageConsumptionKWhPer100Km = 16.08m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 115.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 108.00m
                },

                new CarSpecifications
                {
                    Brand = "Kia",
                    Model = "EV2",
                    Modification = "61 kWh (MY27)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 61.00m,
                    UsableBatteryCapacityKWh = 58.00m,
                    WLTPRangeKm = 453,
                    EstimatedRealRangeKm = 360,
                    AverageConsumptionKWhPer100Km = 16.11m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 115.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 100.00m
                }
            ];
        }
    }
}
