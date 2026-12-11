namespace EVChargeFinder.ViewModels.StationReports
{
    
    using Microsoft.AspNetCore.Mvc.Rendering;
    using EVChargeFinder.InputModels.StationReports;

    public class StationReportsCreateViewModel
    {
        public StationReportsCreateInputModel InputModel { get; set; }
            = new StationReportsCreateInputModel();

        public IEnumerable<SelectListItem> ChargingStations { get; set; }
            = new List<SelectListItem>();

        public IEnumerable<SelectListItem> Connectors { get; set; }
            = new List<SelectListItem>();
    }
}