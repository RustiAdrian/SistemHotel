using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelApp.web.Data.Migrations
{
    /// <inheritdoc />
    public partial class CreareTabeleHotel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clienti",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumeComplet = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clienti", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TipuriCamere",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Denumire = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PretPeNoapte = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipuriCamere", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Camere",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumarCamera = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Etaj = table.Column<int>(type: "int", nullable: false),
                    TipCameraID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Camere", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Camere_TipuriCamere_TipCameraID",
                        column: x => x.TipCameraID,
                        principalTable: "TipuriCamere",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Rezervari",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DataCheckIn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataCheckOut = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ClientID = table.Column<int>(type: "int", nullable: false),
                    CameraID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rezervari", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Rezervari_Camere_CameraID",
                        column: x => x.CameraID,
                        principalTable: "Camere",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Rezervari_Clienti_ClientID",
                        column: x => x.ClientID,
                        principalTable: "Clienti",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Facturi",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SumaTotala = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DataEmiterii = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EsteAchitata = table.Column<bool>(type: "bit", nullable: false),
                    RezervareID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Facturi", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Facturi_Rezervari_RezervareID",
                        column: x => x.RezervareID,
                        principalTable: "Rezervari",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Camere_TipCameraID",
                table: "Camere",
                column: "TipCameraID");

            migrationBuilder.CreateIndex(
                name: "IX_Facturi_RezervareID",
                table: "Facturi",
                column: "RezervareID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rezervari_CameraID",
                table: "Rezervari",
                column: "CameraID");

            migrationBuilder.CreateIndex(
                name: "IX_Rezervari_ClientID",
                table: "Rezervari",
                column: "ClientID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Facturi");

            migrationBuilder.DropTable(
                name: "Rezervari");

            migrationBuilder.DropTable(
                name: "Camere");

            migrationBuilder.DropTable(
                name: "Clienti");

            migrationBuilder.DropTable(
                name: "TipuriCamere");
        }
    }
}
