using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TermProject.Migrations
{
    /// <inheritdoc />
    public partial class initialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Players",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Position = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Number = table.Column<int>(type: "int", nullable: false),
                    Salary = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Players", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SportsActivity",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SportActivity = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EquipmentType = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    EquipmentAmount = table.Column<double>(type: "float", nullable: true),
                    NumberOfPlayers = table.Column<int>(type: "int", nullable: true),
                    NumberOfTeams = table.Column<int>(type: "int", nullable: true),
                    Organizations = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PracticeTime = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SportsActivity", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SportsActivityPlayers",
                columns: table => new
                {
                    SportsActivityID = table.Column<int>(type: "int", nullable: false),
                    PlayerID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SportsActivityPlayers", x => new { x.SportsActivityID, x.PlayerID });
                    table.ForeignKey(
                        name: "FK_SportsActivityPlayers_Players_PlayerID",
                        column: x => x.PlayerID,
                        principalTable: "Players",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SportsActivityPlayers_SportsActivity_SportsActivityID",
                        column: x => x.SportsActivityID,
                        principalTable: "SportsActivity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Players",
                columns: new[] { "Id", "Name", "Number", "Position", "Salary" },
                values: new object[,]
                {
                    { 1, "Tony Hawk", 7, "Snowboard", 5000000.0 },
                    { 2, "Steve Yzerman", 19, "Forward", 1200000.0 },
                    { 3, "Tom Brady", 0, "QB", 50000000.0 }
                });

            migrationBuilder.InsertData(
                table: "SportsActivity",
                columns: new[] { "Id", "EquipmentAmount", "EquipmentType", "NumberOfPlayers", "NumberOfTeams", "Organizations", "PracticeTime", "SportActivity" },
                values: new object[,]
                {
                    { 1, 1000.0, "Skis, Helmut, Poles", 1, null, null, 0m, "Skiing" },
                    { 2, 2500.0, "Helmut, gloves, pads, stick, skates", 12, null, "NHL", 60m, "Hockey" },
                    { 3, 700.0, "Helmut, pads, cleates, Uniforms", 50, 32, null, 0m, "Football" }
                });

            migrationBuilder.InsertData(
                table: "SportsActivityPlayers",
                columns: new[] { "PlayerID", "SportsActivityID" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 2 },
                    { 2, 2 },
                    { 1, 3 },
                    { 3, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_SportsActivityPlayers_PlayerID",
                table: "SportsActivityPlayers",
                column: "PlayerID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SportsActivityPlayers");

            migrationBuilder.DropTable(
                name: "Players");

            migrationBuilder.DropTable(
                name: "SportsActivity");
        }
    }
}
