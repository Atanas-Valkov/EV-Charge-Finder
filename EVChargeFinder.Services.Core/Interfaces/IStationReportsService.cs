namespace EVChargeFinder.Services.Core.Interfaces
{
    using Microsoft.AspNetCore.Mvc.Rendering;

    public interface IStationReportsService
    {
        Task<IEnumerable<SelectListItem>> GetChargingStationsAsync();

        Task<IEnumerable<SelectListItem>> GetConnectorsAsync( int chargingStationId);
    }
}