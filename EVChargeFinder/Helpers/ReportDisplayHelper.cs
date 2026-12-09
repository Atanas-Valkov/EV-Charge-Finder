namespace EVChargeFinder.Helpers
{
    using Data.DbModels.Enums;

    public static class ReportDisplayHelper
    {
        public static string GetReportTypeText(ReportType reportType)
        {
            return reportType switch
            {
                ReportType.OutOfOrder => "Out of Order",
                ReportType.ChargingProblem => "Charging Problem",
                ReportType.Occupied => "Occupied",
                ReportType.Blocked => "Blocked",
                ReportType.IncorrectInformation => "Incorrect Information",
                ReportType.Other => "Other",
                _ => "Unknown"
            };
        }

        public static string GetReportStatusText(ReportStatus status)
        {
            return status switch
            {
                ReportStatus.Active => "Active",
                ReportStatus.Resolved => "Resolved",
                ReportStatus.Expired => "Expired",
                ReportStatus.Rejected => "Rejected",
                _ => "Unknown"
            };
        }

        public static string GetReportStatusCssClass(ReportStatus status)
        {
            return status switch
            {
                ReportStatus.Active => "report-status-active",
                ReportStatus.Resolved => "report-status-resolved",
                ReportStatus.Expired => "report-status-expired",
                ReportStatus.Rejected => "report-status-rejected",
                _ => "report-status-unknown"
            };
        }


        public static string GetReportTypeCssClass(ReportType reportType)
        {
            return reportType switch
            {
                ReportType.OutOfOrder => "report-type-out-of-order",
                ReportType.ChargingProblem => "report-type-charging-problem",
                ReportType.Occupied => "report-type-occupied",
                ReportType.Blocked => "report-type-blocked",
                ReportType.IncorrectInformation => "report-type-incorrect-information",
                ReportType.Other => "report-type-other",
                _ => "report-type-unknown"
            };
        }


    }
}