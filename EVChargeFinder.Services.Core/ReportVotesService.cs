
namespace EVChargeFinder.Services.Core
{
    using Data;
    using Data.DbModels;
    using Data.DbModels.Enums;
    using Interfaces;
    using Microsoft.EntityFrameworkCore;
    using Rules;

    public class ReportVotesService : IReportVotesService
    {
        private readonly ApplicationDbContext _dbContext;

        public ReportVotesService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> VoteAsync( int stationReportId, string userId, VoteType voteType)
        {
            if (!Enum.IsDefined(voteType) || string.IsNullOrWhiteSpace(userId))
            {
                return false;
            }

            DateTime utcNow = DateTime.UtcNow;

            StationReport? report = await _dbContext.StationReports
                .FirstOrDefaultAsync(r =>
                    r.Id == stationReportId &&
                    r.Status == ReportStatus.Active &&
                    (!r.ExpiresAt.HasValue ||
                     r.ExpiresAt.Value > utcNow));

            if (report == null)
            {
                return false;
            }

            ReportVote? existingVote = await _dbContext.ReportVotes
                .FirstOrDefaultAsync(v => v.StationReportId == stationReportId && v.UserId == userId);

            if (existingVote != null)
            {
                if (existingVote.VoteType == voteType)
                {
                    return true;
                }

                existingVote.VoteType = voteType;
                existingVote.UpdatedAt = utcNow;
            }
            else
            {
                ReportVote newVote = new ReportVote
                {
                    StationReportId = stationReportId,
                    UserId = userId,
                    VoteType = voteType,
                    CreatedAt = utcNow
                };

                await _dbContext.ReportVotes.AddAsync(newVote);
            }

            if (voteType == VoteType.StillAnIssue)
            {
                TimeSpan duration = ReportExpirationRules.GetDuration(report.ReportType);
                DateTime newExpiresAt = utcNow.Add(duration);

                if (!report.ExpiresAt.HasValue || newExpiresAt > report.ExpiresAt.Value)
                {
                    report.ExpiresAt = newExpiresAt;
                    report.UpdatedAt = utcNow;
                }
            }

            await _dbContext.SaveChangesAsync();

            if (voteType == VoteType.NoLongerAnIssue)
            {
                await ExpireReportByVotesAsync(report, utcNow);
            }

            return true;
        }

        private async Task ExpireReportByVotesAsync(StationReport report, DateTime utcNow)
        {
            DateTime? lastPositiveVoteAt = await _dbContext.ReportVotes
                .AsNoTracking()
                .Where(v =>
                    v.StationReportId == report.Id &&
                    v.VoteType == VoteType.StillAnIssue)
                .Select(v => (DateTime?)(v.UpdatedAt ?? v.CreatedAt))
                .MaxAsync();

            int negativeVotesCount = await _dbContext.ReportVotes
                .AsNoTracking()
                .CountAsync(v =>
                    v.StationReportId == report.Id &&
                    v.VoteType == VoteType.NoLongerAnIssue &&
                    (!lastPositiveVoteAt.HasValue || (v.UpdatedAt ?? v.CreatedAt) > lastPositiveVoteAt.Value));

            if (negativeVotesCount < 2)
            {
                return;
            }

            report.Status = ReportStatus.Expired;
            report.UpdatedAt = utcNow;

            await _dbContext.SaveChangesAsync();
        }
    }
}
