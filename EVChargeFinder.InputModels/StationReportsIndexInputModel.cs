namespace EVChargeFinder.InputModels.StationReports
{
    using System.ComponentModel.DataAnnotations;
    using EVChargeFinder.Data.DbModels.Enums;

    public class StationReportsIndexInputModel
    {
        [MaxLength(100)]
        public string? SearchTerm { get; set; }

        public ReportType? ReportType { get; set; }

        public ReportStatus? Status { get; set; }

        [Range(1, int.MaxValue)]
        public int PageNumber { get; set; } = 1;
    }
}