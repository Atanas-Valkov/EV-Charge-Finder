namespace EVChargeFinder.ViewModels.FavoriteStations
{
    public class FavoriteStationsIndexItemViewModel
    {
        public int Id { get; set; }

        public int ChargingStationId { get; set; }

        public string StationName { get; set; } = null!;

        public string OperatorName { get; set; } = null!;

        public string? City { get; set; } = null!;

        public string Address { get; set; } = null!;

        public DateTime AddedAt { get; set; }
    }
}