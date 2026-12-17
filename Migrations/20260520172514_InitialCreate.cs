using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Probenmanagement.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Benutzer",
                columns: table => new
                {
                    BenutzerId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Rolle = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Benutzer", x => x.BenutzerId);
                });

            migrationBuilder.CreateTable(
                name: "Brammen",
                columns: table => new
                {
                    BrammeId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Brammennummer = table.Column<string>(type: "TEXT", nullable: false),
                    Material = table.Column<string>(type: "TEXT", nullable: true),
                    ErstelltAm = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Brammen", x => x.BrammeId);
                });

            migrationBuilder.CreateTable(
                name: "Lagerplaetze",
                columns: table => new
                {
                    LagerplatzId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Bezeichnung = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lagerplaetze", x => x.LagerplatzId);
                });

            migrationBuilder.CreateTable(
                name: "Status",
                columns: table => new
                {
                    StatusId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Statusname = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Status", x => x.StatusId);
                });

            migrationBuilder.CreateTable(
                name: "Proben",
                columns: table => new
                {
                    ProbeId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    BrammeId = table.Column<int>(type: "INTEGER", nullable: false),
                    Probentyp = table.Column<string>(type: "TEXT", nullable: false),
                    StatusId = table.Column<int>(type: "INTEGER", nullable: false),
                    LagerplatzId = table.Column<int>(type: "INTEGER", nullable: true),
                    ErstelltVon = table.Column<int>(type: "INTEGER", nullable: true),
                    ErstelltAm = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Proben", x => x.ProbeId);
                    table.ForeignKey(
                        name: "FK_Proben_Benutzer_ErstelltVon",
                        column: x => x.ErstelltVon,
                        principalTable: "Benutzer",
                        principalColumn: "BenutzerId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Proben_Brammen_BrammeId",
                        column: x => x.BrammeId,
                        principalTable: "Brammen",
                        principalColumn: "BrammeId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Proben_Lagerplaetze_LagerplatzId",
                        column: x => x.LagerplatzId,
                        principalTable: "Lagerplaetze",
                        principalColumn: "LagerplatzId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Proben_Status_StatusId",
                        column: x => x.StatusId,
                        principalTable: "Status",
                        principalColumn: "StatusId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Historien",
                columns: table => new
                {
                    HistorieId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProbeId = table.Column<int>(type: "INTEGER", nullable: false),
                    AlterStatus = table.Column<string>(type: "TEXT", nullable: true),
                    NeuerStatus = table.Column<string>(type: "TEXT", nullable: true),
                    GeaendertAm = table.Column<DateTime>(type: "TEXT", nullable: false),
                    GeaendertVon = table.Column<int>(type: "INTEGER", nullable: true),
                    BenutzerId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Historien", x => x.HistorieId);
                    table.ForeignKey(
                        name: "FK_Historien_Benutzer_BenutzerId",
                        column: x => x.BenutzerId,
                        principalTable: "Benutzer",
                        principalColumn: "BenutzerId");
                    table.ForeignKey(
                        name: "FK_Historien_Proben_ProbeId",
                        column: x => x.ProbeId,
                        principalTable: "Proben",
                        principalColumn: "ProbeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Benutzer",
                columns: new[] { "BenutzerId", "Name", "Rolle" },
                values: new object[,]
                {
                    { 1, "Bediener Max", "BEDIENER" },
                    { 2, "Vorarbeiter Eva", "VORARBEITER" },
                    { 3, "Labor Anna", "LABOR" },
                    { 4, "Admin Leo", "ADMIN" }
                });

            migrationBuilder.InsertData(
                table: "Lagerplaetze",
                columns: new[] { "LagerplatzId", "Bezeichnung" },
                values: new object[,]
                {
                    { 1, "Probenständer 1" },
                    { 2, "Probenständer 2" },
                    { 3, "Übergabeplatz Labor" },
                    { 4, "Zwischenlager BBN" }
                });

            migrationBuilder.InsertData(
                table: "Status",
                columns: new[] { "StatusId", "Statusname" },
                values: new object[,]
                {
                    { 1, "angelegt" },
                    { 2, "geschnitten" },
                    { 3, "beschriftet" },
                    { 4, "gelagert" },
                    { 5, "abgeholt" },
                    { 6, "im Labor eingegangen" },
                    { 7, "abgeschlossen" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Brammen_Brammennummer",
                table: "Brammen",
                column: "Brammennummer",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Historien_BenutzerId",
                table: "Historien",
                column: "BenutzerId");

            migrationBuilder.CreateIndex(
                name: "IX_Historien_ProbeId",
                table: "Historien",
                column: "ProbeId");

            migrationBuilder.CreateIndex(
                name: "IX_Lagerplaetze_Bezeichnung",
                table: "Lagerplaetze",
                column: "Bezeichnung",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Proben_BrammeId",
                table: "Proben",
                column: "BrammeId");

            migrationBuilder.CreateIndex(
                name: "IX_Proben_ErstelltVon",
                table: "Proben",
                column: "ErstelltVon");

            migrationBuilder.CreateIndex(
                name: "IX_Proben_LagerplatzId",
                table: "Proben",
                column: "LagerplatzId");

            migrationBuilder.CreateIndex(
                name: "IX_Proben_StatusId",
                table: "Proben",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Status_Statusname",
                table: "Status",
                column: "Statusname",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Historien");

            migrationBuilder.DropTable(
                name: "Proben");

            migrationBuilder.DropTable(
                name: "Benutzer");

            migrationBuilder.DropTable(
                name: "Brammen");

            migrationBuilder.DropTable(
                name: "Lagerplaetze");

            migrationBuilder.DropTable(
                name: "Status");
        }
    }
}
