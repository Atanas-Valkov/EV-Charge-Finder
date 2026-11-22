using EVChargeFinder.Data.DbModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EVChargeFinder.Data.Configuration
{
    public class FavoriteStationConfiguration : IEntityTypeConfiguration<FavoriteStations>
    {
        public void Configure(EntityTypeBuilder<FavoriteStations> builder)
        {

            builder.HasOne<IdentityUser>()
                .WithMany()
                .HasForeignKey(f => f.UserId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(f => f.ChargingStation)
                .WithMany()
                .HasForeignKey(f => f.ChargingStationId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(f => new
            {
                f.UserId,
                f.ChargingStationId
            }).IsUnique();
        }
    }
}