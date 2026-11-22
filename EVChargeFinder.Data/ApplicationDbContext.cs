namespace EVChargeFinder.Data
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
    using DbModels;

    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<ChargingStation> ChargingStations { get; set; } = null!;
        public virtual DbSet<Connector> Connectors { get; set; } = null!;
        public virtual DbSet<ChargingSession> ChargingSessions { get; set; } = null!;
        public virtual DbSet<Operator> Operators { get; set; } = null!;
        public virtual DbSet<FavoriteStations> FavoriteStations { get; set; } = null!;
        public virtual DbSet<CarSpecifications> CarSpecifications { get; set; } = null!;
        public virtual DbSet<Car> Cars { get; set; } = null!;
        public virtual DbSet<StationReport> StationReports { get; set; } = null!;
        public virtual DbSet<ReportVote> ReportVotes { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }

    }
}