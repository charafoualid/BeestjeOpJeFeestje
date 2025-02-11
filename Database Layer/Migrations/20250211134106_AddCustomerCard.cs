using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Database_Layer.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerCard : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CustomerCard",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CustomerCard",
                table: "AspNetUsers");
        }
    }
}
