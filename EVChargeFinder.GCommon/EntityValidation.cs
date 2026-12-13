namespace EVChargeFinder.GCommon
{
    public class EntityValidation
    {
        public static class ChargingStationValidationConst
        {
            public const int NameMinLength = 2;
            public const int NameMaxLength = 150;

            public const int AddressMinLength = 1;
            public const int AddressMaxLength = 150;

            public const int CityMinLength = 2;
            public const int CityMaxLength = 200;

            public const string LatitudeMinValue = "-90";
            public const string LatitudeMaxValue = "90";

            public const string LongitudeMinValue = "-180";
            public const string LongitudeMaxValue = "180";

            public const int DataSourceMinLength = 2;
            public const int DataSourceMaxLength = 200;

            public const int ExternalIdMinLength = 1;
            public const int ExternalIdMaxLength = 100;

            public const int ChargingStationIdMinValue = 1;
            public const int ChargingStationIdMaxValue = int.MaxValue;  

            public const int ChargingStationsSearchMaxLength = 100;

        }

        public static class OperatorValidationConst
        {
            public const int NameMinLength = 2; 
            public const int NameMaxLength = 150;

            public const int WebsiteMinLength = 2;
            public const int WebsiteMaxLength = 100;

            public const int OperatorIdMinValue = 1;
            public const int OperatorIdMaxValue = int.MaxValue;

        }

        public static class ConnectorValidationConst
        {
            public const int ConnectorIdMinValue = 1; 
            public const int ConnectorIdMaxValue = int.MaxValue; 
            public const int ExternalIdMaxLength = 100;
        }

        public static class ChargingSessionsValidationConst
        {
            public const double EnergyKWhMinValue = 0.01;
            public const double EnergyKWhMaxValue = 9999.99;
            public const double AppliedPricePerKWhMinValue = 0.01;
            public const double AppliedPricePerKWhMaxValue = 9999.99;
            public const int ChargingSessionsSearchTermMaxLength = 100;
        }

        public static class CarSpecifications
        {
            public const int BrandMaxLength = 50;
            public const int ModelMaxLength = 100;
            public const int ModificationMaxLength = 100;
            public const int BatteryTypeMaxLength = 100;
            public const int BatteryChemistryMaxLength = 100;
            public const int ACConnectorTypeMaxLength = 50;
            public const int DCConnectorTypeMaxLength = 50;
            public const int DrivetrainMaxLength = 50;

        }

        public static class Car
        {
            public const int NicknameMaxLength = 100;
            public const int CarSpecificationIdMinValue = 1;
            public const int CarSpecificationIdMaxValue = int.MaxValue;
            public const int YearMinValue = 2000;
            public const int YearMaxValue = 2100;
        }

        public static class StationReport
        {
            public const int DescriptionMaxLength = 300;
            public const int PhotoPathMaxLength = 500;
            public const int ChargingStationIdMinValue = 1;
            public const int ChargingStationIdMaxValue = int.MaxValue;
            public const int ConnectorIdMinValue = 1;
            public const int ConnectorIdMaxValue = int.MaxValue;



        }
    }
}