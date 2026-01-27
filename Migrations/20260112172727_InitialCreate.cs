using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarApiDatabase.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Carbrands",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Brand = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carbrands", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Carmodel",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Model = table.Column<string>(type: "TEXT", nullable: true),
                    Image = table.Column<string>(type: "TEXT", nullable: true),
                    CarbrandId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carmodel", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Carmodel_Carbrands_CarbrandId",
                        column: x => x.CarbrandId,
                        principalTable: "Carbrands",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CarSpecifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Engine_type = table.Column<string>(type: "TEXT", nullable: true),
                    Horsepower = table.Column<int>(type: "INTEGER", nullable: true),
                    Top_speed_mph = table.Column<int>(type: "INTEGER", nullable: true),
                    Fuel_economy_mpg = table.Column<int>(type: "INTEGER", nullable: true),
                    Price_usd = table.Column<int>(type: "INTEGER", nullable: true),
                    CarmodelId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarSpecifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CarSpecifications_Carmodel_CarmodelId",
                        column: x => x.CarmodelId,
                        principalTable: "Carmodel",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Carmodel_CarbrandId",
                table: "Carmodel",
                column: "CarbrandId");

            migrationBuilder.CreateIndex(
                name: "IX_CarSpecifications_CarmodelId",
                table: "CarSpecifications",
                column: "CarmodelId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CarSpecifications");

            migrationBuilder.DropTable(
                name: "Carmodel");

            migrationBuilder.DropTable(
                name: "Carbrands");
        }
    }
}
