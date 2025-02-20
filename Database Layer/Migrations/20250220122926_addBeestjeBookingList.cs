using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Database_Layer.Migrations
{
    /// <inheritdoc />
    public partial class addBeestjeBookingList : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BeestjeId1",
                table: "BookingBeestjes",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BookingBeestjes_BeestjeId1",
                table: "BookingBeestjes",
                column: "BeestjeId1");

            migrationBuilder.AddForeignKey(
                name: "FK_BookingBeestjes_Beestjes_BeestjeId1",
                table: "BookingBeestjes",
                column: "BeestjeId1",
                principalTable: "Beestjes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookingBeestjes_Beestjes_BeestjeId1",
                table: "BookingBeestjes");

            migrationBuilder.DropIndex(
                name: "IX_BookingBeestjes_BeestjeId1",
                table: "BookingBeestjes");

            migrationBuilder.DropColumn(
                name: "BeestjeId1",
                table: "BookingBeestjes");
        }
    }
}
