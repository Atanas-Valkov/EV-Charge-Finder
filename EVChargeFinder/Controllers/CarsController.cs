
namespace EVChargeFinder.Controllers
{
    using Services.Core.Interfaces;
    using ViewModels.Cars;
    using Microsoft.AspNetCore.Mvc;
    using InputModels;

    public class CarsController : ControllerBase
    {
        private readonly ICarService _carService;

        public CarsController(ICarService carService)
        {
            _carService = carService;
        }


        [HttpGet]
        public async Task<IActionResult> Index()
        {
            string currentUserId = GetUserId();

            IReadOnlyList<CarsIndexItemViewModel> cars = await _carService.GetIndexAsync(currentUserId);

            CarsIndexViewModel viewModel = new CarsIndexViewModel
            {
                Cars = cars
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            IReadOnlyList<string> brands = await _carService.GetBrandsAsync();

            CarsCreateViewModel viewModel = new CarsCreateViewModel
            {
                InputModel = new CarsCreateInputModel(),
                Brands = brands
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CarsCreateViewModel viewModel)
        {
            if (viewModel.InputModel is null)
            { 
                ModelState.AddModelError(
                    nameof(CarsCreateViewModel.InputModel),
                    "Car information is required.");

                viewModel.Brands = await _carService.GetBrandsAsync();

                return View(viewModel);
            }

            if (!ModelState.IsValid)
            {
                viewModel.Brands = await _carService.GetBrandsAsync();

                return View(viewModel);
            }

            string currentUserId = GetUserId();

            Dictionary<string, string> validationErrors = await _carService.CreateAsync(viewModel.InputModel, currentUserId);

            foreach (KeyValuePair<string, string> error in validationErrors)
            {
                ModelState.AddModelError(
                    $"{nameof(CarsCreateViewModel.InputModel)}.{error.Key}",
                    error.Value);
            }

            if (!ModelState.IsValid)
            {
                viewModel.Brands = await _carService.GetBrandsAsync();

                return View(viewModel);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetModels([FromQuery] string? brand)
        {
            if (string.IsNullOrWhiteSpace(brand))
            {
                return BadRequest(new
                {
                    Error = "Brand is required."
                });
            }

            IReadOnlyList<string> models = await _carService.GetModelsAsync(brand);

            return Json(models);
        }

        [HttpGet]
        public async Task<IActionResult> GetModifications( [FromQuery] string? brand, [FromQuery] string? model)
        {
            if (string.IsNullOrWhiteSpace(brand) || string.IsNullOrWhiteSpace(model))
            {
                return BadRequest(new
                {
                    Error = "Brand and model are required."
                });
            }

            IEnumerable<CarsModificationSelectViewModel> modifications = await _carService.GetModificationsAsync(brand, model);

            return Json(modifications);
        }


        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (!id.HasValue || id.Value <= 0)
            {
                return BadRequest();
            }

            string currentUserId = GetUserId();

            CarsDetailsViewModel? carDetails = await _carService.GetDetailsAsync(id.Value, currentUserId);

            if (carDetails is null)
            {
                return NotFound();
            }

            return View(carDetails);
        }
    }
}
