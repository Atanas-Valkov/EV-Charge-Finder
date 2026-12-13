namespace EVChargeFinder.Services.Core.Interfaces
{
    using Data.DbModels.Enums;

    public interface IReportVotesService
    {
        Task<bool> VoteAsync(int stationReportId, string userId, VoteType voteType);
    }
}