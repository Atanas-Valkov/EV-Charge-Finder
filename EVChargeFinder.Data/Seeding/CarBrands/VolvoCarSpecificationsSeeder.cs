namespace EVChargeFinder.Data.Seeding.CarBrands
{
    using EVChargeFinder.Data.DbModels;

    public static class VolvoCarSpecificationsSeeder
    {
        public static CarSpecifications[] GetCarSpecifications()
        {
            return
            [
                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "C30 Electric",
                    Modification = "24 kWh (2011-2013)",
                    ModelYear = 2011,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 24.00m,
                    UsableBatteryCapacityKWh = 22.70m,
                    WLTPRangeKm = null,
                    EstimatedRealRangeKm = 115,
                    AverageConsumptionKWhPer100Km = 19.74m,
                    MaxACChargingKw = 3.70m,
                    MaxDCChargingKw = 0.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "None",
                    Drivetrain = "FWD",
                    MotorPowerKw = 82.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "XC40 Recharge",
                    Modification = "P8 Twin Motor AWD (2020-2021)",
                    ModelYear = 2020,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 78.00m,
                    UsableBatteryCapacityKWh = 75.00m,
                    WLTPRangeKm = 418,
                    EstimatedRealRangeKm = 335,
                    AverageConsumptionKWhPer100Km = 22.39m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 150.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 300.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "XC40 Recharge",
                    Modification = "P8 Twin Motor AWD (2021-2022)",
                    ModelYear = 2021,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 78.00m,
                    UsableBatteryCapacityKWh = 75.00m,
                    WLTPRangeKm = 420,
                    EstimatedRealRangeKm = 340,
                    AverageConsumptionKWhPer100Km = 22.06m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 150.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 300.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "XC40 Recharge",
                    Modification = "P6 Single Motor FWD (MY22)",
                    ModelYear = 2022,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 69.00m,
                    UsableBatteryCapacityKWh = 67.00m,
                    WLTPRangeKm = 400,
                    EstimatedRealRangeKm = 320,
                    AverageConsumptionKWhPer100Km = 20.94m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 130.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 170.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "XC40 Recharge",
                    Modification = "P8 Twin Motor AWD (MY22)",
                    ModelYear = 2022,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 78.00m,
                    UsableBatteryCapacityKWh = 75.00m,
                    WLTPRangeKm = 425,
                    EstimatedRealRangeKm = 345,
                    AverageConsumptionKWhPer100Km = 21.74m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 150.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 300.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "XC40 Recharge",
                    Modification = "Single Motor RWD (MY24)",
                    ModelYear = 2023,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 69.00m,
                    UsableBatteryCapacityKWh = 67.00m,
                    WLTPRangeKm = 467,
                    EstimatedRealRangeKm = 370,
                    AverageConsumptionKWhPer100Km = 18.11m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 135.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 175.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "XC40 Recharge",
                    Modification = "Single Motor ER RWD (MY24)",
                    ModelYear = 2023,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 82.00m,
                    UsableBatteryCapacityKWh = 79.00m,
                    WLTPRangeKm = 573,
                    EstimatedRealRangeKm = 435,
                    AverageConsumptionKWhPer100Km = 18.16m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 200.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 185.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "XC40 Recharge",
                    Modification = "Twin Motor AWD (MY24)",
                    ModelYear = 2023,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 82.00m,
                    UsableBatteryCapacityKWh = 79.00m,
                    WLTPRangeKm = 535,
                    EstimatedRealRangeKm = 425,
                    AverageConsumptionKWhPer100Km = 18.59m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 200.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 300.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "C40 Recharge",
                    Modification = "Single Motor FWD (2022)",
                    ModelYear = 2022,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 69.00m,
                    UsableBatteryCapacityKWh = 67.00m,
                    WLTPRangeKm = 434,
                    EstimatedRealRangeKm = 340,
                    AverageConsumptionKWhPer100Km = 19.71m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 130.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 170.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "C40 Recharge",
                    Modification = "Twin Motor AWD (2022)",
                    ModelYear = 2022,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 78.00m,
                    UsableBatteryCapacityKWh = 75.00m,
                    WLTPRangeKm = 444,
                    EstimatedRealRangeKm = 350,
                    AverageConsumptionKWhPer100Km = 21.43m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 150.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 300.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "C40 Recharge",
                    Modification = "Single Motor FWD (MY23)",
                    ModelYear = 2022,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 69.00m,
                    UsableBatteryCapacityKWh = 67.00m,
                    WLTPRangeKm = 438,
                    EstimatedRealRangeKm = 340,
                    AverageConsumptionKWhPer100Km = 19.71m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 130.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "FWD",
                    MotorPowerKw = 170.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "C40 Recharge",
                    Modification = "Twin Motor AWD (MY23)",
                    ModelYear = 2022,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 78.00m,
                    UsableBatteryCapacityKWh = 75.00m,
                    WLTPRangeKm = 451,
                    EstimatedRealRangeKm = 355,
                    AverageConsumptionKWhPer100Km = 21.13m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 150.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 300.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "C40 Recharge",
                    Modification = "Single Motor RWD (MY24)",
                    ModelYear = 2023,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 69.00m,
                    UsableBatteryCapacityKWh = 67.00m,
                    WLTPRangeKm = 477,
                    EstimatedRealRangeKm = 380,
                    AverageConsumptionKWhPer100Km = 17.63m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 135.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 175.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "C40 Recharge",
                    Modification = "Single Motor ER RWD (MY24)",
                    ModelYear = 2023,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 82.00m,
                    UsableBatteryCapacityKWh = 79.00m,
                    WLTPRangeKm = 581,
                    EstimatedRealRangeKm = 455,
                    AverageConsumptionKWhPer100Km = 17.36m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 200.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 185.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "C40 Recharge",
                    Modification = "Twin Motor AWD (MY24)",
                    ModelYear = 2023,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 82.00m,
                    UsableBatteryCapacityKWh = 79.00m,
                    WLTPRangeKm = 548,
                    EstimatedRealRangeKm = 425,
                    AverageConsumptionKWhPer100Km = 18.59m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 200.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 300.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "EX40",
                    Modification = "Single Motor RWD (MY25)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 69.00m,
                    UsableBatteryCapacityKWh = 67.00m,
                    WLTPRangeKm = 476,
                    EstimatedRealRangeKm = 370,
                    AverageConsumptionKWhPer100Km = 18.11m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 135.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 175.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "EX40",
                    Modification = "Single Motor ER RWD (MY25)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 82.00m,
                    UsableBatteryCapacityKWh = 79.00m,
                    WLTPRangeKm = 576,
                    EstimatedRealRangeKm = 440,
                    AverageConsumptionKWhPer100Km = 17.95m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 200.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 185.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "EX40",
                    Modification = "Twin Motor AWD (MY25)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 82.00m,
                    UsableBatteryCapacityKWh = 79.00m,
                    WLTPRangeKm = 536,
                    EstimatedRealRangeKm = 425,
                    AverageConsumptionKWhPer100Km = 18.59m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 200.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 300.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "EX40",
                    Modification = "P5 RWD (MY26)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 70.00m,
                    UsableBatteryCapacityKWh = 67.00m,
                    WLTPRangeKm = 478,
                    EstimatedRealRangeKm = 380,
                    AverageConsumptionKWhPer100Km = 17.63m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 150.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 175.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "EX40",
                    Modification = "P5 Long Range RWD (MY26)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 82.00m,
                    UsableBatteryCapacityKWh = 79.00m,
                    WLTPRangeKm = 575,
                    EstimatedRealRangeKm = 440,
                    AverageConsumptionKWhPer100Km = 17.95m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 200.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 185.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "EX40",
                    Modification = "P8 AWD (MY26)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 82.00m,
                    UsableBatteryCapacityKWh = 79.00m,
                    WLTPRangeKm = 535,
                    EstimatedRealRangeKm = 425,
                    AverageConsumptionKWhPer100Km = 18.59m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 200.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 300.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "EC40",
                    Modification = "Single Motor RWD (MY25)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 69.00m,
                    UsableBatteryCapacityKWh = 67.00m,
                    WLTPRangeKm = 487,
                    EstimatedRealRangeKm = 380,
                    AverageConsumptionKWhPer100Km = 17.63m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 135.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 175.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "EC40",
                    Modification = "Single Motor ER RWD (MY25)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 82.00m,
                    UsableBatteryCapacityKWh = 79.00m,
                    WLTPRangeKm = 583,
                    EstimatedRealRangeKm = 450,
                    AverageConsumptionKWhPer100Km = 17.56m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 200.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 185.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "EC40",
                    Modification = "Twin Motor AWD (MY25)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 82.00m,
                    UsableBatteryCapacityKWh = 79.00m,
                    WLTPRangeKm = 548,
                    EstimatedRealRangeKm = 435,
                    AverageConsumptionKWhPer100Km = 18.16m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 200.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 300.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "EC40",
                    Modification = "P5 RWD (MY26)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 70.00m,
                    UsableBatteryCapacityKWh = 67.00m,
                    WLTPRangeKm = 492,
                    EstimatedRealRangeKm = 390,
                    AverageConsumptionKWhPer100Km = 17.18m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 150.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 175.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "EC40",
                    Modification = "P5 Long Range RWD (MY26)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 82.00m,
                    UsableBatteryCapacityKWh = 79.00m,
                    WLTPRangeKm = 591,
                    EstimatedRealRangeKm = 455,
                    AverageConsumptionKWhPer100Km = 17.36m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 200.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 185.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "EC40",
                    Modification = "P8 AWD (MY26)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 82.00m,
                    UsableBatteryCapacityKWh = 79.00m,
                    WLTPRangeKm = 551,
                    EstimatedRealRangeKm = 440,
                    AverageConsumptionKWhPer100Km = 17.95m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 200.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 300.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "EX30",
                    Modification = "Single Motor 51 kWh (MY24)",
                    ModelYear = 2023,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "LFP",
                    BatteryCapacityKWh = 51.00m,
                    UsableBatteryCapacityKWh = 49.00m,
                    WLTPRangeKm = 344,
                    EstimatedRealRangeKm = 275,
                    AverageConsumptionKWhPer100Km = 17.82m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 134.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 200.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "EX30",
                    Modification = "Single Motor ER 69 kWh (MY24)",
                    ModelYear = 2023,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 69.00m,
                    UsableBatteryCapacityKWh = 65.00m,
                    WLTPRangeKm = 480,
                    EstimatedRealRangeKm = 375,
                    AverageConsumptionKWhPer100Km = 17.33m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 153.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 200.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "EX30",
                    Modification = "Twin Motor Performance 69 kWh (MY24)",
                    ModelYear = 2023,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 69.00m,
                    UsableBatteryCapacityKWh = 65.00m,
                    WLTPRangeKm = 460,
                    EstimatedRealRangeKm = 360,
                    AverageConsumptionKWhPer100Km = 18.06m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 153.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 315.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "EX30",
                    Modification = "Single Motor 51 kWh (MY25)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "LFP",
                    BatteryCapacityKWh = 51.00m,
                    UsableBatteryCapacityKWh = 49.00m,
                    WLTPRangeKm = 344,
                    EstimatedRealRangeKm = 275,
                    AverageConsumptionKWhPer100Km = 17.82m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 134.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 200.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "EX30",
                    Modification = "Single Motor ER 69 kWh (MY25)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 69.00m,
                    UsableBatteryCapacityKWh = 65.00m,
                    WLTPRangeKm = 480,
                    EstimatedRealRangeKm = 375,
                    AverageConsumptionKWhPer100Km = 17.33m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 153.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 200.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "EX30",
                    Modification = "Twin Motor Performance (MY25)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 69.00m,
                    UsableBatteryCapacityKWh = 65.00m,
                    WLTPRangeKm = 460,
                    EstimatedRealRangeKm = 360,
                    AverageConsumptionKWhPer100Km = 18.06m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 153.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 315.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "EX30 Cross Country",
                    Modification = "Twin Motor Performance (MY25-26)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 69.00m,
                    UsableBatteryCapacityKWh = 65.00m,
                    WLTPRangeKm = 427,
                    EstimatedRealRangeKm = 335,
                    AverageConsumptionKWhPer100Km = 19.40m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 153.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 315.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "EX30 Cross Country",
                    Modification = "P5 Long Range (MY27)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 69.00m,
                    UsableBatteryCapacityKWh = 65.00m,
                    WLTPRangeKm = 448,
                    EstimatedRealRangeKm = 350,
                    AverageConsumptionKWhPer100Km = 18.57m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 153.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 200.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "EX90",
                    Modification = "Twin Motor (MY24-25)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 111.00m,
                    UsableBatteryCapacityKWh = 107.00m,
                    WLTPRangeKm = 600,
                    EstimatedRealRangeKm = 475,
                    AverageConsumptionKWhPer100Km = 22.53m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 250.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 300.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "EX90",
                    Modification = "Twin Motor Performance (MY24-25)",
                    ModelYear = 2024,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 111.00m,
                    UsableBatteryCapacityKWh = 107.00m,
                    WLTPRangeKm = 590,
                    EstimatedRealRangeKm = 465,
                    AverageConsumptionKWhPer100Km = 23.01m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 250.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 380.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "EX90",
                    Modification = "Twin Motor (MY26-27)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 111.00m,
                    UsableBatteryCapacityKWh = 107.00m,
                    WLTPRangeKm = 616,
                    EstimatedRealRangeKm = 480,
                    AverageConsumptionKWhPer100Km = 22.29m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 350.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 300.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "EX90",
                    Modification = "Twin Motor Performance (MY26-27)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 111.00m,
                    UsableBatteryCapacityKWh = 107.00m,
                    WLTPRangeKm = 604,
                    EstimatedRealRangeKm = 475,
                    AverageConsumptionKWhPer100Km = 22.53m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 350.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 380.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "ES90",
                    Modification = "Single Motor RWD (MY26)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 92.00m,
                    UsableBatteryCapacityKWh = 88.00m,
                    WLTPRangeKm = 650,
                    EstimatedRealRangeKm = 500,
                    AverageConsumptionKWhPer100Km = 17.60m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 300.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 245.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "ES90",
                    Modification = "Twin Motor AWD (MY26)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 106.00m,
                    UsableBatteryCapacityKWh = 102.00m,
                    WLTPRangeKm = 700,
                    EstimatedRealRangeKm = 560,
                    AverageConsumptionKWhPer100Km = 18.21m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 350.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 335.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "ES90",
                    Modification = "Twin Motor Performance AWD (MY26)",
                    ModelYear = 2025,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 106.00m,
                    UsableBatteryCapacityKWh = 102.00m,
                    WLTPRangeKm = 700,
                    EstimatedRealRangeKm = 560,
                    AverageConsumptionKWhPer100Km = 18.21m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 350.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 500.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "EX60",
                    Modification = "P6 RWD (MY27)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 83.00m,
                    UsableBatteryCapacityKWh = 80.00m,
                    WLTPRangeKm = 620,
                    EstimatedRealRangeKm = 485,
                    AverageConsumptionKWhPer100Km = 16.49m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 320.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "RWD",
                    MotorPowerKw = 275.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "EX60",
                    Modification = "P10 AWD (MY27)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 95.00m,
                    UsableBatteryCapacityKWh = 91.00m,
                    WLTPRangeKm = 660,
                    EstimatedRealRangeKm = 520,
                    AverageConsumptionKWhPer100Km = 17.50m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 350.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 375.00m
                },

                new CarSpecifications
                {
                    Brand = "Volvo",
                    Model = "EX60",
                    Modification = "P12 AWD (MY27)",
                    ModelYear = 2026,
                    BatteryType = "Lithium-ion",
                    BatteryChemistry = "NMC",
                    BatteryCapacityKWh = 117.00m,
                    UsableBatteryCapacityKWh = 112.00m,
                    WLTPRangeKm = 810,
                    EstimatedRealRangeKm = 560,
                    AverageConsumptionKWhPer100Km = 20.00m,
                    MaxACChargingKw = 11.00m,
                    MaxDCChargingKw = 370.00m,
                    ACConnectorType = "Type 2",
                    DCConnectorType = "CCS",
                    Drivetrain = "AWD",
                    MotorPowerKw = 500.00m
                }
            ];
        }
    }
}
