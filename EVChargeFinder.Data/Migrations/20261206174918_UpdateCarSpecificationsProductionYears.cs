using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EVChargeFinder.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCarSpecificationsProductionYears : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ModelYear",
                table: "CarSpecifications",
                newName: "ProductionStartYear");

            migrationBuilder.AddColumn<int>(
                name: "ProductionEndYear",
                table: "CarSpecifications",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProductionEndYear",
                table: "CarSpecifications");

            migrationBuilder.RenameColumn(
                name: "ProductionStartYear",
                table: "CarSpecifications",
                newName: "ModelYear");
        }
    }
}
