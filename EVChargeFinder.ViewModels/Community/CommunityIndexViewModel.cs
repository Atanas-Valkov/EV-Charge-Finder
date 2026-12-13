namespace EVChargeFinder.ViewModels.Community
{
    public class CommunityIndexViewModel
    {

        public int ActiveReports { get; set; }

        public int ResolvedReports { get; set; }

        public int ExpiringSoonReports { get; set; }

        public int TotalReports { get; set; }

        public int ActiveContributors { get; set; }

        public double ResolvedPercentage { get; set; }

        public IReadOnlyList<CommunityLatestReportViewModel> LatestReports { get; set; }
            = new List<CommunityLatestReportViewModel>();
    }
}