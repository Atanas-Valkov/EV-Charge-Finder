namespace EVChargeFinder.Data.Seeding.CarBrands
{
    using EVChargeFinder.Data.DbModels;

    public static class BMWCarSpecificationsSeeder
    {
        public static CarSpecifications[] GetCarSpecifications()
        {
            return
            [
                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "i3",
                    Modification = "60 Ah (2013-2017)",
                    ModelYear = 2013,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC333",
                    BatteryCapacityKWh = 21.60m,
                    UsableBatteryCapacityKWh = 18.80m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 115,
                    AverageConsumptionKWhPer100Km = 16.30m,
                    MaxACChargingKw = 7.40m,
                    MaxDCChargingKw = 47.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 125.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "i3",
                    Modification = "94 Ah (2016-2017)",
                    ModelYear = 2016,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC333",
                    BatteryCapacityKWh = 33.20m,
                    UsableBatteryCapacityKWh = 27.20m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 165,
                    AverageConsumptionKWhPer100Km = 16.50m,
                    MaxACChargingKw = 7.40m,
                    MaxDCChargingKw = 49.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 125.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "i3",
                    Modification = "94 Ah (2017-2018)",
                    ModelYear = 2017,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC333",
                    BatteryCapacityKWh = 33.20m,
                    UsableBatteryCapacityKWh = 27.20m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 165,
                    AverageConsumptionKWhPer100Km = 16.50m,
                    MaxACChargingKw = 7.40m,
                    MaxDCChargingKw = 49.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 125.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "i3s",
                    Modification = "94 Ah (2017-2018)",
                    ModelYear = 2017,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC333",
                    BatteryCapacityKWh = 33.20m,
                    UsableBatteryCapacityKWh = 27.20m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 160,
                    AverageConsumptionKWhPer100Km = 17.00m,
                    MaxACChargingKw = 7.40m,
                    MaxDCChargingKw = 49.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 135.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "i3",
                    Modification = "120 Ah (2018-2022)",
                    ModelYear = 2018,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC622",
                    BatteryCapacityKWh = 42.20m,
                    UsableBatteryCapacityKWh = 37.90m,
                    WLTPRangeKm = 308,
                    EstimatedRealRangeKm = 235,
                    AverageConsumptionKWhPer100Km = 16.10m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 49.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 125.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "i3s",
                    Modification = "120 Ah (2018-2022)",
                    ModelYear = 2018,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC622",
                    BatteryCapacityKWh = 42.20m,
                    UsableBatteryCapacityKWh = 37.90m,
                    WLTPRangeKm = 283,
                    EstimatedRealRangeKm = 230,
                    AverageConsumptionKWhPer100Km = 16.50m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 49.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 135.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "iX3",
                    Modification = "MY21 (2020-2021)",
                    ModelYear = 2021,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC811",
                    BatteryCapacityKWh = 80.00m,
                    UsableBatteryCapacityKWh = 74.00m,
                    WLTPRangeKm = 460,
                    EstimatedRealRangeKm = 385,
                    AverageConsumptionKWhPer100Km = 19.20m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 155.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 210.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "iX3",
                    Modification = "MY22-24 (2021-2024)",
                    ModelYear = 2022,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC811",
                    BatteryCapacityKWh = 80.00m,
                    UsableBatteryCapacityKWh = 74.00m,
                    WLTPRangeKm = 471,
                    EstimatedRealRangeKm = 385,
                    AverageConsumptionKWhPer100Km = 19.20m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 155.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 210.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "iX3",
                    Modification = "40 (MY26)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 87.50m,
                    UsableBatteryCapacityKWh = 82.60m,
                    WLTPRangeKm = 637,
                    EstimatedRealRangeKm = 500,
                    AverageConsumptionKWhPer100Km = 16.50m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 300.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 235.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "iX3",
                    Modification = "50 xDrive (MY26)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 115.00m,
                    UsableBatteryCapacityKWh = 108.70m,
                    WLTPRangeKm = 805,
                    EstimatedRealRangeKm = 635,
                    AverageConsumptionKWhPer100Km = 17.10m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 400.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 345.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "iX1",
                    Modification = "eDrive20 (MY26)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC811",
                    BatteryCapacityKWh = 66.50m,
                    UsableBatteryCapacityKWh = 65.20m,
                    WLTPRangeKm = 516,
                    EstimatedRealRangeKm = 400,
                    AverageConsumptionKWhPer100Km = 16.30m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 130.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 150.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "iX1",
                    Modification = "xDrive30 (MY26)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC811",
                    BatteryCapacityKWh = 66.50m,
                    UsableBatteryCapacityKWh = 65.20m,
                    WLTPRangeKm = 468,
                    EstimatedRealRangeKm = 390,
                    AverageConsumptionKWhPer100Km = 16.70m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 130.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 230.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "iX2",
                    Modification = "eDrive20 (MY26)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC811",
                    BatteryCapacityKWh = 66.50m,
                    UsableBatteryCapacityKWh = 65.20m,
                    WLTPRangeKm = 516,
                    EstimatedRealRangeKm = 405,
                    AverageConsumptionKWhPer100Km = 16.10m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 130.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 150.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "iX2",
                    Modification = "xDrive30 (MY26)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC811",
                    BatteryCapacityKWh = 66.50m,
                    UsableBatteryCapacityKWh = 65.20m,
                    WLTPRangeKm = 477,
                    EstimatedRealRangeKm = 395,
                    AverageConsumptionKWhPer100Km = 16.50m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 130.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 230.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "i4",
                    Modification = "eDrive40 (2021-2024)",
                    ModelYear = 2021,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 83.90m,
                    UsableBatteryCapacityKWh = 80.70m,
                    WLTPRangeKm = 589,
                    EstimatedRealRangeKm = 515,
                    AverageConsumptionKWhPer100Km = 15.70m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 207.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 250.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "i4",
                    Modification = "M50 (2021-2024)",
                    ModelYear = 2021,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 83.90m,
                    UsableBatteryCapacityKWh = 80.70m,
                    WLTPRangeKm = 519,
                    EstimatedRealRangeKm = 450,
                    AverageConsumptionKWhPer100Km = 17.90m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 207.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 400.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "i4",
                    Modification = "M50 (2024-2025)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 83.90m,
                    UsableBatteryCapacityKWh = 81.30m,
                    WLTPRangeKm = 522,
                    EstimatedRealRangeKm = 450,
                    AverageConsumptionKWhPer100Km = 18.10m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 205.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 400.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "i4",
                    Modification = "eDrive35 (2025-2026)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 70.30m,
                    UsableBatteryCapacityKWh = 67.10m,
                    WLTPRangeKm = 514,
                    EstimatedRealRangeKm = 435,
                    AverageConsumptionKWhPer100Km = 15.40m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 180.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 210.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "i4",
                    Modification = "eDrive40 (2025-2026)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 83.90m,
                    UsableBatteryCapacityKWh = 81.30m,
                    WLTPRangeKm = 613,
                    EstimatedRealRangeKm = 525,
                    AverageConsumptionKWhPer100Km = 15.50m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 205.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 250.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "i4",
                    Modification = "xDrive40 (2025-2026)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 83.90m,
                    UsableBatteryCapacityKWh = 81.30m,
                    WLTPRangeKm = 546,
                    EstimatedRealRangeKm = 495,
                    AverageConsumptionKWhPer100Km = 16.40m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 205.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 295.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "i4",
                    Modification = "M60 xDrive (2025-2026)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 83.90m,
                    UsableBatteryCapacityKWh = 81.30m,
                    WLTPRangeKm = 551,
                    EstimatedRealRangeKm = 465,
                    AverageConsumptionKWhPer100Km = 17.50m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 205.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 442.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "i5",
                    Modification = "eDrive40 Sedan (MY23-24)",
                    ModelYear = 2023,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 84.40m,
                    UsableBatteryCapacityKWh = 81.20m,
                    WLTPRangeKm = 582,
                    EstimatedRealRangeKm = 470,
                    AverageConsumptionKWhPer100Km = 17.30m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 206.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 250.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "i5",
                    Modification = "eDrive40 Sedan (MY25)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 84.40m,
                    UsableBatteryCapacityKWh = 81.20m,
                    WLTPRangeKm = 627,
                    EstimatedRealRangeKm = 480,
                    AverageConsumptionKWhPer100Km = 16.90m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 206.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 250.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "i5",
                    Modification = "M60 xDrive Sedan (MY25)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 84.40m,
                    UsableBatteryCapacityKWh = 81.20m,
                    WLTPRangeKm = 540,
                    EstimatedRealRangeKm = 430,
                    AverageConsumptionKWhPer100Km = 18.90m,
                    MaxACChargingKw = 22.00m,
                    MaxDCChargingKw = 206.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 442.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "i5",
                    Modification = "eDrive40 Touring (MY24)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 84.40m,
                    UsableBatteryCapacityKWh = 81.20m,
                    WLTPRangeKm = 560,
                    EstimatedRealRangeKm = 455,
                    AverageConsumptionKWhPer100Km = 17.80m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 206.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 250.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "i5",
                    Modification = "xDrive40 Touring (MY24)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 84.40m,
                    UsableBatteryCapacityKWh = 81.20m,
                    WLTPRangeKm = 520,
                    EstimatedRealRangeKm = 440,
                    AverageConsumptionKWhPer100Km = 18.50m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 206.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 290.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "i5",
                    Modification = "xDrive40 Touring (MY25)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 84.40m,
                    UsableBatteryCapacityKWh = 81.20m,
                    WLTPRangeKm = 561,
                    EstimatedRealRangeKm = 450,
                    AverageConsumptionKWhPer100Km = 18.00m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 206.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 290.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "i5",
                    Modification = "M60 xDrive Touring (MY25)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 84.40m,
                    UsableBatteryCapacityKWh = 81.20m,
                    WLTPRangeKm = 522,
                    EstimatedRealRangeKm = 425,
                    AverageConsumptionKWhPer100Km = 19.10m,
                    MaxACChargingKw = 22.00m,
                    MaxDCChargingKw = 206.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 442.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "i7",
                    Modification = "eDrive50 (MY23-26)",
                    ModelYear = 2023,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 105.70m,
                    UsableBatteryCapacityKWh = 101.70m,
                    WLTPRangeKm = 611,
                    EstimatedRealRangeKm = 520,
                    AverageConsumptionKWhPer100Km = 19.60m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 200.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 335.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "i7",
                    Modification = "M70 xDrive (MY23-26)",
                    ModelYear = 2023,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 105.70m,
                    UsableBatteryCapacityKWh = 101.70m,
                    WLTPRangeKm = 560,
                    EstimatedRealRangeKm = 490,
                    AverageConsumptionKWhPer100Km = 20.80m,
                    MaxACChargingKw = 22.00m,
                    MaxDCChargingKw = 200.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 485.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "i7",
                    Modification = "60 xDrive (MY27)",
                    ModelYear = 2027,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 117.00m,
                    UsableBatteryCapacityKWh = 112.50m,
                    WLTPRangeKm = 727,
                    EstimatedRealRangeKm = 560,
                    AverageConsumptionKWhPer100Km = 20.10m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 250.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 400.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "i7",
                    Modification = "M70 xDrive (MY27)",
                    ModelYear = 2027,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 117.00m,
                    UsableBatteryCapacityKWh = 112.40m,
                    WLTPRangeKm = 686,
                    EstimatedRealRangeKm = 530,
                    AverageConsumptionKWhPer100Km = 21.20m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 250.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 500.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "iX",
                    Modification = "xDrive40 (2021-2025)",
                    ModelYear = 2021,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 76.60m,
                    UsableBatteryCapacityKWh = 71.00m,
                    WLTPRangeKm = 425,
                    EstimatedRealRangeKm = 360,
                    AverageConsumptionKWhPer100Km = 19.70m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 148.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 240.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "iX",
                    Modification = "xDrive50 (2021-2025)",
                    ModelYear = 2021,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 111.50m,
                    UsableBatteryCapacityKWh = 105.20m,
                    WLTPRangeKm = 630,
                    EstimatedRealRangeKm = 505,
                    AverageConsumptionKWhPer100Km = 20.80m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 195.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 385.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "iX",
                    Modification = "M60 (2022-2025)",
                    ModelYear = 2022,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 111.50m,
                    UsableBatteryCapacityKWh = 105.20m,
                    WLTPRangeKm = 566,
                    EstimatedRealRangeKm = 485,
                    AverageConsumptionKWhPer100Km = 21.70m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 195.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 455.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "iX",
                    Modification = "xDrive45 (2025-2026)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 100.00m,
                    UsableBatteryCapacityKWh = 94.80m,
                    WLTPRangeKm = 602,
                    EstimatedRealRangeKm = 470,
                    AverageConsumptionKWhPer100Km = 20.20m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 175.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 300.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "iX",
                    Modification = "xDrive60 (2025-2026)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 115.00m,
                    UsableBatteryCapacityKWh = 109.10m,
                    WLTPRangeKm = 701,
                    EstimatedRealRangeKm = 525,
                    AverageConsumptionKWhPer100Km = 20.80m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 195.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 400.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "iX",
                    Modification = "M70 xDrive (2025-2026)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 115.00m,
                    UsableBatteryCapacityKWh = 108.90m,
                    WLTPRangeKm = 600,
                    EstimatedRealRangeKm = 500,
                    AverageConsumptionKWhPer100Km = 21.80m,
                    MaxACChargingKw = 22.00m,
                    MaxDCChargingKw = 195.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 485.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "i4",
                    Modification = "eDrive35 (2022-2024)",
                    ModelYear = 2022,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 70.20m,
                    UsableBatteryCapacityKWh = 67.00m,
                    WLTPRangeKm = 483,
                    EstimatedRealRangeKm = 430,
                    AverageConsumptionKWhPer100Km = 15.60m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 180.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 210.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "i4",
                    Modification = "eDrive35 (2024-2025)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 70.30m,
                    UsableBatteryCapacityKWh = 67.10m,
                    WLTPRangeKm = 500,
                    EstimatedRealRangeKm = 430,
                    AverageConsumptionKWhPer100Km = 15.60m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 180.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 210.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "i4",
                    Modification = "eDrive40 (2024-2025)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 83.90m,
                    UsableBatteryCapacityKWh = 81.30m,
                    WLTPRangeKm = 600,
                    EstimatedRealRangeKm = 515,
                    AverageConsumptionKWhPer100Km = 15.80m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 205.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 250.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "i4",
                    Modification = "xDrive40 (2024-2025)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 83.90m,
                    UsableBatteryCapacityKWh = 81.30m,
                    WLTPRangeKm = 548,
                    EstimatedRealRangeKm = 490,
                    AverageConsumptionKWhPer100Km = 16.60m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 205.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 295.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "iX1",
                    Modification = "eDrive20 (MY23-25)",
                    ModelYear = 2023,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC811",
                    BatteryCapacityKWh = 66.50m,
                    UsableBatteryCapacityKWh = 64.70m,
                    WLTPRangeKm = 475,
                    EstimatedRealRangeKm = 390,
                    AverageConsumptionKWhPer100Km = 16.60m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 128.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 150.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "iX1",
                    Modification = "xDrive30 (MY23-25)",
                    ModelYear = 2023,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC811",
                    BatteryCapacityKWh = 66.50m,
                    UsableBatteryCapacityKWh = 64.70m,
                    WLTPRangeKm = 440,
                    EstimatedRealRangeKm = 380,
                    AverageConsumptionKWhPer100Km = 17.00m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 128.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 230.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "iX2",
                    Modification = "eDrive20 (MY23-25)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC811",
                    BatteryCapacityKWh = 66.50m,
                    UsableBatteryCapacityKWh = 64.70m,
                    WLTPRangeKm = 478,
                    EstimatedRealRangeKm = 395,
                    AverageConsumptionKWhPer100Km = 16.40m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 128.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 150.00m
                },

                new CarSpecifications
                {
                    Brand = "BMW",
                    Model = "iX2",
                    Modification = "xDrive30 (MY23-25)",
                    ModelYear = 2023,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC811",
                    BatteryCapacityKWh = 66.50m,
                    UsableBatteryCapacityKWh = 64.70m,
                    WLTPRangeKm = 449,
                    EstimatedRealRangeKm = 385,
                    AverageConsumptionKWhPer100Km = 16.80m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 128.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 230.00m
                }

            ];
        }
    }
}
