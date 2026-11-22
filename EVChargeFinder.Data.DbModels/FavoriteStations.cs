using System.ComponentModel.DataAnnotations.Schema;

namespace EVChargeFinder.Data.DbModels
{
    using Microsoft.EntityFrameworkCore;
    using System.ComponentModel.DataAnnotations;

    [Index(nameof(UserId), nameof(ChargingStationId), IsUnique = true)]
    public class FavoriteStations
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = null!;

        public DateTime Type { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(ChargingStation))]
        public int ChargingStationId { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual ChargingStation ChargingStation { get; set; } = null!;
    }
}