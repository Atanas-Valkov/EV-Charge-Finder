namespace EVChargeFinder.Services.Core
{
    using Data;
    using Data.DbModels.Enums;
    using Interfaces;
    using Microsoft.EntityFrameworkCore;
    using ViewModels.Community;

    public class CommunityService : ICommunityService
    {
        private readonly ApplicationDbContext _dbContext;

        public CommunityService(ApplicationDbContext context)
        {
            _dbContext = context;
        }


        public async Task<CommunityIndexViewModel> GetIndexAsync()
        {
            DateTime utcNow = DateTime.UtcNow;
            DateTime expirationThreshold = utcNow.AddHours(24);

            int activeReports = await _dbContext.StationReports
                .CountAsync(r => r.Status == ReportStatus.Active);

            int resolvedReports = await _dbContext.StationReports
                .CountAsync(r => r.Status == ReportStatus.Resolved);

            int expiringSoonReports = await _dbContext.StationReports
                .CountAsync(r =>
                    r.Status == ReportStatus.Active &&
                    r.ExpiresAt.HasValue &&
                    r.ExpiresAt.Value > utcNow &&
                    r.ExpiresAt.Value <= expirationThreshold);

            int totalReports = await _dbContext.StationReports .CountAsync();

            List<CommunityLatestReportViewModel> lastReports = await _dbContext.StationReports
                    .AsNoTracking()
                    .OrderByDescending(r => r.CreatedAt)
                    .ThenByDescending(r => r.Id)
                    .Take(5)
                    .Select(r => new CommunityLatestReportViewModel
                    {
                        Id = r.Id,
                        CreatedAt = r.CreatedAt,
                        Description = r.Description,
                        OperatorName = r.ChargingStation.Operator.Name,
                        ReportedBy = r.User.UserName ?? "Unknown",
                        StationAddress = r.ChargingStation.Address,
                        StationName = r.ChargingStation.Name,
                        ReportType = r.ReportType,
                        Status = r.Status,

                        StillAnIssueVotes = _dbContext.ReportVotes
                            .Count(v =>
                                v.StationReportId == r.Id &&
                                v.VoteType == VoteType.StillAnIssue),

                        NoLongerAnIssueVotes = _dbContext.ReportVotes
                            .Count(v =>
                                v.StationReportId == r.Id &&
                                v.VoteType == VoteType.NoLongerAnIssue)
                    })
                    .ToListAsync();

            double resolvedPercentage = totalReports > 0
                ? Math.Round((double)resolvedReports / totalReports * 100, 1)
                : 0;

            CommunityIndexViewModel viewModel = new CommunityIndexViewModel
            {
                ActiveReports = activeReports,
                TotalReports = totalReports,
                ResolvedReports = resolvedReports,
                ExpiringSoonReports = expiringSoonReports,
                LatestReports = lastReports,
                ResolvedPercentage = resolvedPercentage
            };

            return viewModel;
        }
    }
}