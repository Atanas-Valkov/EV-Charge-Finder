namespace EVChargeFinder.ViewModels.StationReports
{
    using Data.DbModels.Enums;

    public class StationReportsDetailsViewModel
    {
        public int Id { get; set; }

        public string StationName { get; set; } = null!;

        public string OperatorName { get; set; } = null!;

        public string StationAddress { get; set; } = null!;

        public int ChargingStationId { get; set; }

        public int? ConnectorId { get; set; }

        public string? ConnectorName { get; set; }

        public ReportType ReportType { get; set; }

        public ReportStatus Status { get; set; }

        public string? Description { get; set; }

        public string? PhotoPath { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public DateTime? ExpiresAt { get; set; }

        public DateTime? ResolvedAt { get; set; }

        public string ReportedBy { get; set; } = null!;

        public int StillAnIssueVotes { get; set; }

        public int NoLongerAnIssueVotes { get; set; }

        public VoteType? CurrentUserVote { get; set; }
    }
}