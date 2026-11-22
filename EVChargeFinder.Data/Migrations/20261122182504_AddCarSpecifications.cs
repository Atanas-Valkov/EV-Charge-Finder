using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EVChargeFinder.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCarSpecifications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CarSpecifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Brand = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Model = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Modification = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ModelYear = table.Column<int>(type: "int", nullable: false),
                    BatteryType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BatteryChemistry = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BatteryCapacityKWh = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: true),
                    UsableBatteryCapacityKWh = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: true),
                    WLTPRangeKm = table.Column<int>(type: "int", nullable: true),
                    EstimatedRealRangeKm = table.Column<int>(type: "int", nullable: true),
                    AverageConsumptionKWhPer100Km = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: true),
                    MaxACChargingKw = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: true),
                    MaxDCChargingKw = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: true),
                    ACConnectorType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DCConnectorType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Drivetrain = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    MotorPowerKw = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarSpecifications", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CarSpecifications");
        }
    }
}
