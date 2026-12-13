namespace EVChargeFinder.ViewModels.StationReports
{
    using Data.DbModels.Enums;

    public class StationReportsIndexItemViewModel
    {
        public int Id { get; set; }

        public string StationName { get; set; } = null!;

        public string OperatorName { get; set; } = null!;

        public string StationAddress { get; set; } = null!;

        public ReportType ReportType { get; set; }

        public ReportStatus Status { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? ExpiresAt { get; set; }

        public string ReportedBy { get; set; } = null!;
    }
}