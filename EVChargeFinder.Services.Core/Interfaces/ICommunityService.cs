namespace EVChargeFinder.Services.Core.Interfaces
{
    using EVChargeFinder.ViewModels.Community;

    public interface ICommunityService
    {
        Task<CommunityIndexViewModel> GetIndexAsync();
    }
}