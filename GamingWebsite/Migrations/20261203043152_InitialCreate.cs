using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GamingWebsite.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Heroes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Difficulty = table.Column<int>(type: "int", nullable: false),
                    IsMyMain = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Heroes", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Heroes",
                columns: new[] { "Id", "Description", "Difficulty", "IsMyMain", "Name", "Role" },
                values: new object[,]
                {
                    { 1, "Long-range healer with a biotic rifle, sleep dart and Biotic Grenade.", 4, true, "Ana", "Support" },
                    { 2, "Frontline support with a flail, shield, Repair Packs and team-wide armor.", 3, true, "Brigitte", "Support" },
                    { 3, "Flying healer who heals or boosts damage with her Caduceus Staff.", 2, false, "Mercy", "Support" },
                    { 4, "Speedy wall-riding support who heals and speed-boosts with music.", 3, false, "Lucio", "Support" },
                    { 5, "Ninja healer with Protection Suzu that cleanses and makes allies invulnerable.", 4, false, "Kiriko", "Support" },
                    { 6, "Armored knight with a huge barrier shield and a hammer.", 2, false, "Reinhardt", "Tank" },
                    { 7, "Mech pilot who can eat projectiles with her Defense Matrix.", 3, false, "D.Va", "Tank" },
                    { 8, "Fast flanker who blinks and rewinds time.", 4, false, "Tracer", "Damage" },
                    { 9, "Reliable rifle-wielding soldier with sprint and a healing field.", 2, false, "Soldier: 76", "Damage" },
                    { 10, "Cyborg ninja who deflects projectiles and dashes through enemies.", 5, false, "Genji", "Damage" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Heroes");
        }
    }
}
