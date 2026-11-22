namespace EVChargeFinder.Data.DbModels
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;
    using Enums;

    [Index(nameof(StationReportId), nameof(UserId), IsUnique = true)]
    public class ReportVote
    {
        [Key]
        public int Id { get; set; }
        public VoteType VoteType { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }


        [ForeignKey(nameof(StationReport))]
        public int StationReportId { get; set; }

        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual StationReport StationReport { get; set; } = null!;


        [ForeignKey(nameof(User))]
        public string UserId { get; set; } = null!;

        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual IdentityUser User { get; set; } = null!;
    }
}