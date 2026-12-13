namespace EVChargeFinder.Controllers
{
    using System.Security.Claims;
    using Data.DbModels.Enums;
    using Services.Core.Interfaces;
    using Microsoft.AspNetCore.Mvc;

    public class ReportVotesController : ControllerBase
    {
        private readonly IReportVotesService _reportVotesService;

        public ReportVotesController( IReportVotesService reportVotesService)
        {
            _reportVotesService = reportVotesService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Vote( int stationReportId, VoteType voteType)
        {
            string? userId = User.FindFirstValue( ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            bool voteSucceeded = await _reportVotesService.VoteAsync( stationReportId, userId, voteType);

            if (!voteSucceeded)
            {
                TempData["ErrorMessage"] = "The vote could not be submitted.";
            }
            else
            {
                TempData["SuccessMessage"] = "Your vote has been recorded.";
            }

            return RedirectToAction( "Details", "StationReports", new { id = stationReportId });
        }
    }
}