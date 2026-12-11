namespace EVChargeFinder.Controllers
{
    using EVChargeFinder.ViewModels.StationReports;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using Services.Core.Interfaces;
    using ViewModels.StationReports;

    public class StationReportsController : ControllerBase
    {
        private readonly IStationReportsService _stationReportsService;

        public StationReportsController( IStationReportsService stationReportsService)
        {
            _stationReportsService = stationReportsService;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            StationReportsCreateViewModel viewModel = new StationReportsCreateViewModel
            {
                ChargingStations = await _stationReportsService.GetChargingStationsAsync()
            };


            return View(viewModel);
        }


        [HttpGet]
        public async Task<IActionResult> GetConnectors(int chargingStationId)
        {
            if (chargingStationId <= 0)
            {
                return BadRequest();
            }

            IEnumerable<SelectListItem> connectors = await _stationReportsService.GetConnectorsAsync(chargingStationId);

            return Json(connectors.Select(c => new
            {
                value = c.Value,
                text = c.Text
            }));
        }

    }
}