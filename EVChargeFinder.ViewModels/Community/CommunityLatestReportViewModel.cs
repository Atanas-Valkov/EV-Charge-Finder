namespace EVChargeFinder.ViewModels.Community
{
    using EVChargeFinder.Data.DbModels.Enums;

    public class CommunityLatestReportViewModel
    {
        public int Id { get; set; }

        public string StationName { get; set; } = null!;

        public string OperatorName { get; set; } = null!;

        public string StationAddress { get; set; } = null!;

        public ReportType ReportType { get; set; }

        public ReportStatus Status { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }

        public string ReportedBy { get; set; } = null!;

        public int StillAnIssueVotes { get; set; }

        public int NoLongerAnIssueVotes { get; set; }
    }
}