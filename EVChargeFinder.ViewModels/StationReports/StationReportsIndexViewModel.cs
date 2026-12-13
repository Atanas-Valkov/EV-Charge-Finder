namespace EVChargeFinder.ViewModels.StationReports
{
    using EVChargeFinder.InputModels.StationReports;

    public class StationReportsIndexViewModel
    {
        public StationReportsIndexInputModel InputModel { get; set; }
            = new StationReportsIndexInputModel();

        public IReadOnlyList<StationReportsIndexItemViewModel> Reports { get; set; }
            = new List<StationReportsIndexItemViewModel>();

        public int TotalReports { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        public int TotalPages => (int)Math.Ceiling((double)TotalReports / PageSize);
    }
}