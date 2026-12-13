namespace EVChargeFinder.Services.Core.Interfaces
{
    using Microsoft.AspNetCore.Mvc.Rendering;
    using InputModels.StationReports;
    using ViewModels.StationReports;

    public interface IStationReportsService
    {
        Task<IEnumerable<SelectListItem>> GetChargingStationsAsync();
        Task<IEnumerable<SelectListItem>> GetConnectorsAsync(int chargingStationId);
        Task<Dictionary<string, string>> CreateAsync(StationReportsCreateInputModel inputModel, string currentUserId);
        Task<StationReportsDetailsViewModel?> GetDetailsAsync(int id, string? currentUserId);
        Task<StationReportsIndexViewModel> GetIndexAsync(StationReportsIndexInputModel inputModel);
    }
}