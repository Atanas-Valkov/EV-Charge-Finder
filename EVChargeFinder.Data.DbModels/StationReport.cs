namespace EVChargeFinder.Data.DbModels
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;
    using static GCommon.EntityValidation.StationReport;
    using Enums;

    public class StationReport
    {
        [Key]
        public int Id { get; set; }

        public ReportType ReportType { get; set; }

        [MaxLength(DescriptionMaxLength)]
        public string? Description { get; set; }

        [MaxLength(PhotoPathMaxLength)]
        public string? PhotoPath { get; set; }

        public ReportStatus Status { get; set; } = ReportStatus.Active;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public DateTime? ExpiresAt { get; set; }

        public DateTime? ResolvedAt { get; set; }

        [ForeignKey(nameof(ChargingStation))]
        public int ChargingStationId { get; set; }

        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual ChargingStation ChargingStation { get; set; } = null!;

        [ForeignKey(nameof(Connector))]
        public int? ConnectorId { get; set; }

        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual Connector? Connector { get; set; }

        [ForeignKey(nameof(User))]
        public string UserId { get; set; } = null!;

        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual IdentityUser User { get; set; } = null!;
    }
}