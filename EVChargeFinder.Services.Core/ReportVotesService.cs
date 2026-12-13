
namespace EVChargeFinder.Services.Core
{
    using Data;
    using Data.DbModels;
    using Data.DbModels.Enums;
    using Interfaces;
    using Microsoft.EntityFrameworkCore;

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

            bool reportIsActive = await _dbContext.StationReports
                .AsNoTracking()
                .AnyAsync(report => report.Id == stationReportId && report.Status == ReportStatus.Active && (!report.ExpiresAt.HasValue || report.ExpiresAt.Value > utcNow));

            if (!reportIsActive)
            {
                return false;
            }

            ReportVote? existingVote = await _dbContext.ReportVotes
                .FirstOrDefaultAsync(vote => vote.StationReportId == stationReportId && vote.UserId == userId);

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

            await _dbContext.SaveChangesAsync();

            return true;
        }
    }
}
