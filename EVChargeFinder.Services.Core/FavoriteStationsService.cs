using EVChargeFinder.Data.DbModels;

namespace EVChargeFinder.Services.Core
{
    using Data;
    using Interfaces;
    using Microsoft.EntityFrameworkCore;
    using ViewModels.FavoriteStations;

    public class FavoriteStationsService : IFavoriteStationsService
    {
        private readonly ApplicationDbContext _dbContext;

        public FavoriteStationsService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<FavoriteStationsIndexViewModel> GetIndexAsync( string currentUserId)
        {
            FavoriteStationsIndexItemViewModel[] stations = await _dbContext.FavoriteStations
                .AsNoTracking()
                .Where(fs => fs.UserId == currentUserId)
                .OrderByDescending(fs => fs.AddedAt)
                .ThenByDescending(fs => fs.Id)
                .Select(fs => new FavoriteStationsIndexItemViewModel
                {
                    Id = fs.Id,
                    ChargingStationId = fs.ChargingStationId,
                    StationName = fs.ChargingStation.Name,
                    OperatorName = fs.ChargingStation.Operator.Name,
                    City = fs.ChargingStation.City,
                    Address = fs.ChargingStation.Address,
                    AddedAt = fs.AddedAt
                })
                .ToArrayAsync();

            return new FavoriteStationsIndexViewModel
            {
                Stations = stations
            };
        }

        public async Task<bool> AddAsync(int chargingStationId, string currentUserId)
        {
            bool stationExists = await _dbContext.ChargingStations
                .AnyAsync(cs => cs.Id == chargingStationId);

            if (!stationExists)
            {
                return false;
            }

            bool alreadyFavorite = await _dbContext.FavoriteStations
                .AnyAsync(fs => fs.ChargingStationId == chargingStationId && fs.UserId == currentUserId);

            if (alreadyFavorite)
            {
                return false;
            }

            FavoriteStations favoriteStation = new FavoriteStations
            {
                ChargingStationId = chargingStationId,
                UserId = currentUserId,
                AddedAt = DateTime.UtcNow
            };

            await _dbContext.FavoriteStations.AddAsync(favoriteStation);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RemoveAsync(int chargingStationId, string currentUserId)
        {
            FavoriteStations? favoriteStation = await _dbContext .FavoriteStations
                .SingleOrDefaultAsync(fs =>
                    fs.ChargingStationId == chargingStationId &&
                    fs.UserId == currentUserId);

            if (favoriteStation == null)
            {
                return false;
            }

            _dbContext.FavoriteStations.Remove(favoriteStation);

            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> IsFavoriteAsync(int chargingStationId, string currentUserId)
        {
            return await _dbContext.FavoriteStations
                .AnyAsync(fs => fs.ChargingStationId == chargingStationId && fs.UserId == currentUserId);
        }

        public async Task<HashSet<int>> GetFavoriteStationIdsAsync( string currentUserId)
        {
            return await _dbContext.FavoriteStations
                .AsNoTracking()
                .Where(fs => fs.UserId == currentUserId)
                .Select(fs => fs.ChargingStationId)
                .ToHashSetAsync();
        }
    }
}