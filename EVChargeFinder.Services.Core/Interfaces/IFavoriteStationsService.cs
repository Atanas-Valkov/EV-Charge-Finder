namespace EVChargeFinder.Services.Core.Interfaces
{
    using ViewModels.FavoriteStations;

    public interface IFavoriteStationsService
    {
        Task<FavoriteStationsIndexViewModel> GetIndexAsync( string currentUserId);

        Task<bool> AddAsync( int chargingStationId, string currentUserId);

        Task<bool> RemoveAsync( int chargingStationId, string currentUserId);

        Task<bool> IsFavoriteAsync( int chargingStationId, string currentUserId);

        Task<HashSet<int>> GetFavoriteStationIdsAsync( string currentUserId);
    }
}