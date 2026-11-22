using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EVChargeFinder.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCarsAndChargingSessionCarRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Type",
                table: "FavoriteStations",
                newName: "AddedAt");

            migrationBuilder.AddColumn<int>(
                name: "CarId",
                table: "ChargingSessions",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Cars",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Nickname = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsArchived = table.Column<bool>(type: "bit", nullable: false),
                    CarSpecificationId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cars", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cars_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Cars_CarSpecifications_CarSpecificationId",
                        column: x => x.CarSpecificationId,
                        principalTable: "CarSpecifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChargingSessions_CarId",
                table: "ChargingSessions",
                column: "CarId");

            migrationBuilder.CreateIndex(
                name: "IX_Cars_CarSpecificationId",
                table: "Cars",
                column: "CarSpecificationId");

            migrationBuilder.CreateIndex(
                name: "IX_Cars_UserId",
                table: "Cars",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_ChargingSessions_Cars_CarId",
                table: "ChargingSessions",
                column: "CarId",
                principalTable: "Cars",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChargingSessions_Cars_CarId",
                table: "ChargingSessions");

            migrationBuilder.DropTable(
                name: "Cars");

            migrationBuilder.DropIndex(
                name: "IX_ChargingSessions_CarId",
                table: "ChargingSessions");

            migrationBuilder.DropColumn(
                name: "CarId",
                table: "ChargingSessions");

            migrationBuilder.RenameColumn(
                name: "AddedAt",
                table: "FavoriteStations",
                newName: "Type");
        }
    }
}
