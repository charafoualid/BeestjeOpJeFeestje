using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Database_Layer.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Beestjes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naam = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Type = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    Prijs = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Afbeelding = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Beestjes", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Beestjes",
                columns: new[] { "Id", "Afbeelding", "Naam", "Prijs", "Type" },
                values: new object[,]
                {
                    { 1, "/img/aap.jpg", "Aap", 120.00m, 0 },
                    { 2, "/img/olifant.jpg", "Olifant", 600.00m, 0 },
                    { 3, "/img/zebra.jpg", "Zebra", 300.00m, 0 },
                    { 4, "/img/leeuw.jpg", "Leeuw", 500.00m, 0 },
                    { 5, "/img/hond.jpg", "Hond", 100.00m, 1 },
                    { 6, "/img/ezel.jpg", "Ezel", 250.00m, 1 },
                    { 7, "/img/koe.jpg", "Koe", 150.00m, 1 },
                    { 8, "/img/eend.jpg", "Eend", 50.00m, 1 },
                    { 9, "/img/kuiken.jpg", "Kuiken", 30.00m, 1 },
                    { 10, "/img/pinguin.jpg", "Pinguïn", 200.00m, 2 },
                    { 11, "/img/ijsbeer.jpg", "IJsbeer", 400.00m, 2 },
                    { 12, "/img/zeehond.jpg", "Zeehond", 250.00m, 2 },
                    { 13, "/img/kameel.jpg", "Kameel", 350.00m, 3 },
                    { 14, "/img/slang.jpg", "Slang", 80.00m, 3 },
                    { 15, "/img/trex.jpg", "T-Rex", 1000.00m, 4 },
                    { 16, "/img/unicorn.jpg", "Unicorn", 5000.00m, 4 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Beestjes");
        }
    }
}
