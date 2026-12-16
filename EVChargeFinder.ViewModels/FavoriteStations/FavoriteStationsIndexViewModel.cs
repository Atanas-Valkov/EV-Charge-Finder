namespace EVChargeFinder.ViewModels.FavoriteStations
{
    public class FavoriteStationsIndexViewModel
    {
        public IReadOnlyList<FavoriteStationsIndexItemViewModel> Stations { get; set; } =
            new List<FavoriteStationsIndexItemViewModel>();
    }
}