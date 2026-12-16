namespace EVChargeFinder.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Services.Core.Interfaces;
    using System.Security.Claims;
    using ViewModels.FavoriteStations;

    public class FavoriteStationsController : ControllerBase
    {
        private readonly IFavoriteStationsService _favoriteStationsService;

        public FavoriteStationsController( IFavoriteStationsService favoriteStationsService)
        {
            _favoriteStationsService = favoriteStationsService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            string? currentUserId = User.FindFirstValue( ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized();
            }

            FavoriteStationsIndexViewModel viewModel = await _favoriteStationsService.GetIndexAsync(currentUserId);

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int chargingStationId)
        {
            string? currentUserId = User.FindFirstValue( ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized();
            }

            bool result = await _favoriteStationsService.AddAsync(chargingStationId, currentUserId);

            return Json(new
            {
                success = result
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int chargingStationId)
        {
            string? currentUserId = User.FindFirstValue( ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized();
            }

            bool result = await _favoriteStationsService
                .RemoveAsync(chargingStationId, currentUserId);

            return Json(new
            {
                success = result
            });
        }
    }
}