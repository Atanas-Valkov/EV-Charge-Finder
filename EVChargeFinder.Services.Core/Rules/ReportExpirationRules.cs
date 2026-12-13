namespace EVChargeFinder.Services.Core.Rules
{
    using Data.DbModels.Enums;

    public static class ReportExpirationRules
    {
        public static TimeSpan GetDuration(ReportType reportType)
        {
            return reportType switch
            {
                ReportType.Occupied => TimeSpan.FromMinutes(30),
                ReportType.Blocked => TimeSpan.FromHours(2),
                ReportType.ChargingProblem => TimeSpan.FromHours(24),
                ReportType.OutOfOrder => TimeSpan.FromHours(72),
                ReportType.IncorrectInformation => TimeSpan.FromDays(7),
                ReportType.Other => TimeSpan.FromHours(24),

                _ => throw new ArgumentOutOfRangeException(nameof(reportType))
            };
        }
    }
}