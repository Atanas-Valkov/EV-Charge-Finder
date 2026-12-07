using System.Text.Json.Nodes;
using EVChargeFinder.GCommon;

namespace EVChargeFinder.Services.Core
{
    using Data;
    using Data.DbModels;
    using Interfaces;
    using Microsoft.EntityFrameworkCore;
    using ViewModels.Cars;
    using InputModels;
    using static EntityValidation.Car;


    public class CarService : ICarService
    {
        private readonly ApplicationDbContext _dbContext;

        public CarService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyList<CarsIndexItemViewModel>> GetIndexAsync(string currentUserId)
        {
            if (string.IsNullOrWhiteSpace(currentUserId))
            {
                throw new ArgumentException("User ID cannot be empty.", nameof(currentUserId));
            }

            IQueryable<Car> carsQuery = _dbContext.Cars
                .AsNoTracking()
                .Where(c => c.UserId == currentUserId && !c.IsArchived);

            CarsIndexItemViewModel[] cars = await carsQuery
                .OrderBy(c => c.CarSpecification.Brand)
                .ThenBy(c => c.CarSpecification.Model)
                .ThenByDescending(c => c.Year)
                .Select(c => new CarsIndexItemViewModel
                {
                    Id = c.Id,
                    Brand = c.CarSpecification.Brand,
                    Model = c.CarSpecification.Model,
                    Modification = c.CarSpecification.Modification,
                    Year = c.Year,
                    Nickname = c.Nickname,
                    BatteryCapacityKWh = c.CarSpecification.BatteryCapacityKWh,
                    MaxACChargingKw = c.CarSpecification.MaxACChargingKw,
                    MaxDCChargingKw = c.CarSpecification.MaxDCChargingKw
                })
                .ToArrayAsync();

            return cars;
        }

        public async Task<IReadOnlyList<string>> GetBrandsAsync()
        {
            IQueryable<string> brandsQuery = _dbContext.CarSpecifications
                .AsNoTracking()
                .Select(c => c.Brand)
                .Distinct()
                .OrderBy(b => b);

            string[] brands = await brandsQuery.ToArrayAsync();

            return brands;
        }

        public async Task<IReadOnlyList<string>> GetModelsAsync(string brand)
        {
            if (string.IsNullOrWhiteSpace(brand))
            {
                throw new ArgumentException("Brand cannot be empty.", nameof(brand));
            }

            brand = brand.Trim();

            IQueryable<string> modelQuery = _dbContext.CarSpecifications
                .AsNoTracking()
                .Where(cs => cs.Brand == brand)
                .Select(cs => cs.Model)
                .Distinct()
                .OrderBy(m => m);

            string[] models = await modelQuery.ToArrayAsync();

            return models;
        }


        public async Task<IReadOnlyList<CarsModificationSelectViewModel>> GetModificationsAsync(string brand, string model)
        {
            if (string.IsNullOrWhiteSpace(brand))
            {
                throw new ArgumentException("Brand cannot be empty.", nameof(brand));
            }

            if (string.IsNullOrWhiteSpace(model))
            {
                throw new ArgumentException("Model cannot be empty.", nameof(model));
            }

            brand = brand.Trim();
            model = model.Trim();

            IQueryable<CarsModificationSelectViewModel> modificationsQuery = _dbContext.CarSpecifications
                .AsNoTracking()
                .Where(cs => cs.Brand == brand && cs.Model == model)
                .OrderBy(cs => cs.Modification)
                .ThenBy(cs => cs.ProductionStartYear)
                .Select(cs => new CarsModificationSelectViewModel
                {
                    CarSpecificationId = cs.Id,
                    Modification = cs.Modification,
                    ProductionStartYear = cs.ProductionStartYear,
                    ProductionEndYear = cs.ProductionEndYear
                });

            CarsModificationSelectViewModel[] modifications = await modificationsQuery.ToArrayAsync();

            return modifications;
        }



        public async Task<Dictionary<string, string>> CreateAsync( CarsCreateInputModel inputModel, string currentUserId)
        {
            if (string.IsNullOrWhiteSpace(currentUserId))
            {
                throw new ArgumentException("User ID cannot be empty.", nameof(currentUserId));
            }

            ArgumentNullException.ThrowIfNull(inputModel);

            Dictionary<string, string> validationErrors = new Dictionary<string, string>();

            if (string.IsNullOrWhiteSpace(inputModel.Brand))
            {
                validationErrors.Add(nameof(inputModel.Brand), "Brand is required.");
            }

            if (string.IsNullOrWhiteSpace(inputModel.Model))
            {
                validationErrors.Add(nameof(inputModel.Model), "Model is required.");
            }

            if (!inputModel.CarSpecificationId.HasValue || inputModel.CarSpecificationId.Value <= 0)
            {
                validationErrors.Add(nameof(inputModel.CarSpecificationId), "Select a valid car modification.");
            }

            if (!inputModel.Year.HasValue || inputModel.Year.Value < YearMinValue || inputModel.Year.Value > DateTime.Today.Year)
            {
                validationErrors.Add(nameof(inputModel.Year), "Select a valid vehicle year.");
            }

            string? nickname = inputModel.Nickname?.Trim();

            if (nickname?.Length > NicknameMaxLength)
            {
                validationErrors.Add( nameof(inputModel.Nickname), $"Nickname cannot exceed {NicknameMaxLength} characters.");

            }

            if (validationErrors.Count > 0)
            {
                return validationErrors;
            }

            string brand = inputModel.Brand!.Trim();
            string model = inputModel.Model!.Trim();

            CarSpecifications? specification = await _dbContext.CarSpecifications
                .AsNoTracking()
                .FirstOrDefaultAsync(cs =>
                    cs.Id == inputModel.CarSpecificationId!.Value &&
                    cs.Brand == brand &&
                    cs.Model == model);

            if (specification is null)
            {
                validationErrors.Add( nameof(inputModel.CarSpecificationId), "The selected car specification is invalid.");

                return validationErrors;
            }

            int vehicleYear = inputModel.Year!.Value;

            if (vehicleYear < specification.ProductionStartYear)
            {
                validationErrors.Add( nameof(inputModel.Year), $"Vehicle year cannot be earlier than {specification.ProductionStartYear} for this specification.");

                return validationErrors;
            }

            if (specification.ProductionEndYear.HasValue && vehicleYear > specification.ProductionEndYear.Value)
            {
                validationErrors.Add(
                    nameof(inputModel.Year),
                    $"Vehicle year cannot be later than {specification.ProductionEndYear.Value} for this specification.");

                return validationErrors;
            }

            Car car = new Car
            {
                CarSpecificationId = specification.Id,
                Year = vehicleYear,
                Nickname = string.IsNullOrWhiteSpace(nickname)
                    ? null
                    : nickname,
                UserId = currentUserId,
                IsArchived = false
            };

            await _dbContext.Cars.AddAsync(car);
            await _dbContext.SaveChangesAsync();

            return validationErrors;
        }


        public async Task<CarsDetailsViewModel?> GetDetailsAsync(int carId, string currentUserId)
        {
            if (carId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(carId));
            }

            if (string.IsNullOrWhiteSpace(currentUserId))
            {
                throw new ArgumentException("User ID cannot be empty.", nameof(currentUserId));
            }

            IQueryable<Car> carsQuery = _dbContext.Cars
                .AsNoTracking()
                .Where(c => c.Id == carId && c.UserId == currentUserId && !c.IsArchived);

            CarsDetailsViewModel? carDetails = await carsQuery
                .Select(c => new CarsDetailsViewModel
                {
                    Id = c.Id,
                    Brand = c.CarSpecification.Brand,
                    Model = c.CarSpecification.Model,
                    Modification = c.CarSpecification.Modification,
                    ProductionStartYear = c.CarSpecification.ProductionStartYear,
                    ProductionEndYear = c.CarSpecification.ProductionEndYear,
                    Year = c.Year,
                    Nickname = c.Nickname,

                    BatteryType = c.CarSpecification.BatteryType,
                    BatteryChemistry = c.CarSpecification.BatteryChemistry,
                    BatteryCapacityKWh = c.CarSpecification.BatteryCapacityKWh,
                    UsableBatteryCapacityKWh = c.CarSpecification.UsableBatteryCapacityKWh,

                    WLTPRangeKm = c.CarSpecification.WLTPRangeKm,
                    EstimatedRealRangeKm = c.CarSpecification.EstimatedRealRangeKm,
                    AverageConsumptionKWhPer100Km = c.CarSpecification.AverageConsumptionKWhPer100Km,

                    MaxACChargingKw = c.CarSpecification.MaxACChargingKw,
                    MaxDCChargingKw = c.CarSpecification.MaxDCChargingKw,

                    ACConnectorType = c.CarSpecification.ACConnectorType,
                    DCConnectorType = c.CarSpecification.DCConnectorType,

                    Drivetrain = c.CarSpecification.Drivetrain,
                    MotorPowerKw = c.CarSpecification.MotorPowerKw
                })
                .FirstOrDefaultAsync();

            return carDetails;
        }

        public async Task<CarsEditViewModel?> GetEditAsync(int carId, string currentUserId)
        {
            Car? car = await _dbContext.Cars
                .AsNoTracking()
                .Include(c => c.CarSpecification)
                .FirstOrDefaultAsync(c => c.Id == carId && c.UserId == currentUserId && !c.IsArchived);

            if (car is null)
            {
                return null;
            }

            CarsEditViewModel viewModel = new CarsEditViewModel
            {
                Id = car.Id,

                InputModel = new CarsCreateInputModel
                {
                    Brand = car.CarSpecification.Brand,
                    Model = car.CarSpecification.Model,
                    CarSpecificationId = car.CarSpecificationId,
                    Year = car.Year,
                    Nickname = car.Nickname
                },

                Brands = await GetBrandsAsync()
            };

            return viewModel;
        }


        public async Task<Dictionary<string, string>?> EditAsync( int id, CarsCreateInputModel inputModel, string currentUserId)
        {
            if (string.IsNullOrWhiteSpace(currentUserId))
            {
                throw new ArgumentException("User ID cannot be empty.", nameof(currentUserId));
            }

            ArgumentNullException.ThrowIfNull(inputModel);

            Dictionary<string, string> validationErrors = new Dictionary<string, string>();

            Car? car = await _dbContext.Cars
                .FirstOrDefaultAsync(c =>
                    c.Id == id &&
                    c.UserId == currentUserId &&
                    !c.IsArchived);

            if (car is null)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(inputModel.Brand))
            {
                validationErrors.Add(nameof(inputModel.Brand), "Brand is required.");
            }

            if (string.IsNullOrWhiteSpace(inputModel.Model))
            {
                validationErrors.Add(nameof(inputModel.Model), "Model is required.");
            }

            if (!inputModel.CarSpecificationId.HasValue || inputModel.CarSpecificationId.Value <= 0)
            {
                validationErrors.Add( nameof(inputModel.CarSpecificationId), "Select a valid car modification.");
            }

            if (!inputModel.Year.HasValue || inputModel.Year.Value < YearMinValue || inputModel.Year.Value > DateTime.Today.Year)
            {
                validationErrors.Add( nameof(inputModel.Year), "Select a valid vehicle year.");
            }

            string? nickname = inputModel.Nickname?.Trim();

            if (nickname?.Length > NicknameMaxLength)
            {
                validationErrors.Add( nameof(inputModel.Nickname), $"Nickname cannot exceed {NicknameMaxLength} characters.");
            }

            if (validationErrors.Count > 0)
            {
                return validationErrors;
            }

            string brand = inputModel.Brand!.Trim();
            string model = inputModel.Model!.Trim();

            CarSpecifications? specification = await _dbContext.CarSpecifications
                .AsNoTracking()
                .FirstOrDefaultAsync(cs =>
                    cs.Id == inputModel.CarSpecificationId!.Value &&
                    cs.Brand == brand &&
                    cs.Model == model);

            if (specification is null)
            {
                validationErrors.Add( nameof(inputModel.CarSpecificationId), "The selected car specification is invalid.");

                return validationErrors;
            }

            int vehicleYear = inputModel.Year!.Value;

            if (vehicleYear < specification.ProductionStartYear)
            {
                validationErrors.Add( nameof(inputModel.Year), $"Vehicle year cannot be earlier than {specification.ProductionStartYear} for this specification.");

                return validationErrors;
            }

            if (specification.ProductionEndYear.HasValue && vehicleYear > specification.ProductionEndYear.Value)
            {
                validationErrors.Add( nameof(inputModel.Year), $"Vehicle year cannot be later than {specification.ProductionEndYear.Value} for this specification.");

                return validationErrors;
            }

            car.CarSpecificationId = specification.Id;
            car.Year = vehicleYear;
            car.Nickname = string.IsNullOrWhiteSpace(nickname)
                ? null
                : nickname;

            await _dbContext.SaveChangesAsync();

            return validationErrors;
        }


        public async Task<CarsDeleteViewModel?> GetDeleteAsync(int id, string currentUserId)
        {
            if (string.IsNullOrWhiteSpace(currentUserId))
            {
                throw new ArgumentException( "User ID cannot be empty.", nameof(currentUserId));
            }

            CarsDeleteViewModel? viewModel = await _dbContext.Cars
                .AsNoTracking()
                .Where(c =>
                    c.Id == id &&
                    c.UserId == currentUserId &&
                    !c.IsArchived)
                .Select(c => new CarsDeleteViewModel
                {
                    Id = c.Id,
                    Brand = c.CarSpecification.Brand,
                    Model = c.CarSpecification.Model,
                    Modification = c.CarSpecification.Modification,
                    Year = c.Year,
                    Nickname = c.Nickname
                })
                .FirstOrDefaultAsync();

            return viewModel;
        }


        public async Task<bool> DeleteAsync(int id, string currentUserId)
        {
            if (string.IsNullOrWhiteSpace(currentUserId))
            {
                throw new ArgumentException( "User ID cannot be empty.", nameof(currentUserId));
            }

            Car? car = await _dbContext.Cars
                .FirstOrDefaultAsync(c =>
                    c.Id == id &&
                    c.UserId == currentUserId &&
                    !c.IsArchived);

            if (car is null)
            {
                return false;
            }

            car.IsArchived = true;

            await _dbContext.SaveChangesAsync();

            return true;
        }

    }
}