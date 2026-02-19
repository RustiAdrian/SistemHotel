using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelApp.web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AdaugareOptiuniRezervare : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CuCuratenie",
                table: "Rezervari",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CuMicDejun",
                table: "Rezervari",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CuCuratenie",
                table: "Rezervari");

            migrationBuilder.DropColumn(
                name: "CuMicDejun",
                table: "Rezervari");
        }
    }
}
