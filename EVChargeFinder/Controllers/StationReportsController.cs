namespace EVChargeFinder.Controllers
{
    using InputModels.StationReports;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using Services.Core.Interfaces;
    using ViewModels.StationReports;
    using System.Security.Claims;

    public class StationReportsController : ControllerBase
    {
        private readonly IStationReportsService _stationReportsService;

        public StationReportsController(IStationReportsService stationReportsService)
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StationReportsCreateViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(viewModel);
                return View(viewModel);
            }

            string? currentUserId = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(currentUserId))
            {
                return Challenge();
            }

            try
            {
                Dictionary<string, string> validationErrors =
                    await _stationReportsService.CreateAsync(viewModel.InputModel, currentUserId);

                foreach (KeyValuePair<string, string> error in validationErrors)
                {
                    ModelState.AddModelError($"{nameof(StationReportsCreateViewModel.InputModel)}.{error.Key}",
                        error.Value);
                }

                if (!ModelState.IsValid)
                {
                    await PopulateDropdownsAsync(viewModel);
                    return View(viewModel);
                }

                TempData["SuccessMessage"] = "Your station report has been submitted successfully.";

                return RedirectToAction("Index", "Community");
            }
            catch (Exception exception)
            {
                ModelState.AddModelError(string.Empty, "An unexpected error occurred while submitting your report.");

                await PopulateDropdownsAsync(viewModel);
                return View(viewModel);
            }
        }


        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            string? currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            StationReportsDetailsViewModel? viewModel = await _stationReportsService.GetDetailsAsync(id, currentUserId);

            if (viewModel == null)
            {
                return NotFound();
            }

            return View(viewModel);
        }


        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Index([FromQuery] StationReportsIndexInputModel inputModel)
        {
            StationReportsIndexViewModel viewModel = await _stationReportsService.GetIndexAsync(inputModel);

            return View(viewModel);
        }


        private async Task PopulateDropdownsAsync(StationReportsCreateViewModel viewModel)
        {
            viewModel.ChargingStations = await _stationReportsService.GetChargingStationsAsync();

            if (viewModel.InputModel.ChargingStationId > 0)
            {
                viewModel.Connectors = await _stationReportsService.GetConnectorsAsync(
                    viewModel.InputModel.ChargingStationId);
            }
        }
    }
}