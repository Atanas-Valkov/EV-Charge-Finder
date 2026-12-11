namespace EVChargeFinder.Services.Core
{
    using Data;
    using Interfaces;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using Microsoft.EntityFrameworkCore;

    public class StationReportsService : IStationReportsService
    {
        private readonly ApplicationDbContext _dbContext;

        public StationReportsService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<SelectListItem>> GetChargingStationsAsync()
        {
            List<SelectListItem> chargingStations = await _dbContext.ChargingStations
                    .AsNoTracking()
                    .OrderBy(s => s.Name)
                    .ThenBy(s => s.Address)
                    .Select(s => new SelectListItem
                    {
                        Value = s.Id.ToString(),
                        Text = $"{s.Name} - {s.Address}"
                    })
                    .ToListAsync();

            return chargingStations;
        }

        public async Task<IEnumerable<SelectListItem>> GetConnectorsAsync(
            int chargingStationId)
        {
            List<SelectListItem> connectors = await _dbContext.Connectors
                .AsNoTracking()
                .Where(c => c.ChargingStationId == chargingStationId)
                .OrderBy(c => c.ConnectorNumber)
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = $"Connector {c.ConnectorNumber} - " +
                           $"{c.ConnectorType} - " +
                           $"{c.PowerKw:0.##} kW"
                })
                .ToListAsync();

            return connectors;
        }


    }
}