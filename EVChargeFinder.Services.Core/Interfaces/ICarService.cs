namespace EVChargeFinder.Services.Core.Interfaces
{
    using ViewModels.Cars;
    using InputModels;

    public interface ICarService
    {
        Task<IReadOnlyList<CarsIndexItemViewModel>> GetIndexAsync(string currentUserId);
        Task<IReadOnlyList<string>> GetBrandsAsync();
        Task<IReadOnlyList<string>> GetModelsAsync(string brand);
        Task<IReadOnlyList<CarsModificationSelectViewModel>> GetModificationsAsync(string brand, string model);
        Task<Dictionary<string, string>> CreateAsync(CarsCreateInputModel inputModel, string currentUserId);
        Task<CarsDetailsViewModel?> GetDetailsAsync( int carId, string currentUserId);
    }
}