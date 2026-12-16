namespace EVChargeFinder.Controllers
{
    using Data;
    using Microsoft.AspNetCore.Mvc;
    using System.Security.Claims;
    using ViewModels.ChargingStations;
    using InputModels;
    using Services.Core.Interfaces;
    using Microsoft.AspNetCore.Authorization;
    public class ChargingStationsController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IChargingStationService _chargingStationService;
        private readonly IFavoriteStationsService _favoriteStationsService;

        public ChargingStationsController(ApplicationDbContext dbContext, IChargingStationService chargingStationService, IFavoriteStationsService favoriteStationsService)
        {
            _dbContext = dbContext;
            _chargingStationService = chargingStationService;
            _favoriteStationsService = favoriteStationsService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Index(int pageNumber = 1)
        {
            ChargingStationsIndexViewModel model = await _chargingStationService.GetIndexAsync(pageNumber);

            await SetFavoriteStationsAsync(model);

            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (!id.HasValue || id <= 0)
            {
                return BadRequest();
            }

            ChargingStationDetailsViewModel? viewModel = await _chargingStationService.GetDetailsAsync(id.Value);

            if (viewModel == null)
            {
                return NotFound();
            }

            return View(viewModel);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Search([FromQuery] ChargingStationsSearchInputModel inputModel)
        {
            ChargingStationsSearchInputModel filters = ModelState.IsValid
                ? inputModel
                : new ChargingStationsSearchInputModel();

            ChargingStationsIndexViewModel viewModel = await _chargingStationService.SearchAsync(filters);

            if (ModelState.IsValid && inputModel.OperatorId.HasValue && viewModel.Operators.All(o => o.Id != inputModel.OperatorId.Value))
            {
                ModelState.AddModelError(
                    nameof(inputModel.OperatorId),
                    "The selected operator does not exist.");
            }

            viewModel.SearchTerm = inputModel.SearchTerm?.Trim();
            viewModel.SelectedChargingType = inputModel.ChargingType;
            viewModel.SelectedStatus = inputModel.Status;
            viewModel.SelectedOperatorId = inputModel.OperatorId;
            viewModel.SelectedConnectorType = inputModel.ConnectorType;

            await SetFavoriteStationsAsync(viewModel);

            return View("Index", viewModel);
        }

        private async Task SetFavoriteStationsAsync(ChargingStationsIndexViewModel viewModel)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return;
            }

            string? currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserId))
            {
                return;
            }

            HashSet<int> favoriteStationIds = await _favoriteStationsService
                    .GetFavoriteStationIdsAsync(currentUserId);

            foreach (ChargingStationIndexItemViewModel station in viewModel.Stations)
            {
                station.IsFavorite = favoriteStationIds.Contains(station.Id);
            }
        }
    }
}