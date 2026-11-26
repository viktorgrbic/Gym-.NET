using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Osobe",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ime = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Prezime = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Tip = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    DatumUclanjenja = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TipClanarine = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Specijalnost = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Osobe", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Treninzi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naziv = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DatumIVreme = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrajanjeMin = table.Column<int>(type: "int", nullable: false),
                    Kapacitet = table.Column<int>(type: "int", nullable: false),
                    TrenerId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Treninzi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Treninzi_Osobe_TrenerId",
                        column: x => x.TrenerId,
                        principalTable: "Osobe",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Rezervacije",
                columns: table => new
                {
                    ClanId = table.Column<int>(type: "int", nullable: false),
                    TreningId = table.Column<int>(type: "int", nullable: false),
                    DatumRezervacije = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rezervacije", x => new { x.ClanId, x.TreningId });
                    table.ForeignKey(
                        name: "FK_Rezervacije_Osobe_ClanId",
                        column: x => x.ClanId,
                        principalTable: "Osobe",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Rezervacije_Treninzi_TreningId",
                        column: x => x.TreningId,
                        principalTable: "Treninzi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Osobe",
                columns: new[] { "Id", "Email", "Ime", "Prezime", "Specijalnost", "Tip" },
                values: new object[,]
                {
                    { 1, "milan.stankovic@teretana.rs", "Milan", "Stanković", "Joga i pilates", "Trener" },
                    { 2, "ivana.savic@teretana.rs", "Ivana", "Savić", "Kardio i HIIT", "Trener" },
                    { 3, "dusan.nikolic@teretana.rs", "Dušan", "Nikolić", "Trening snage", "Trener" }
                });

            migrationBuilder.InsertData(
                table: "Osobe",
                columns: new[] { "Id", "DatumUclanjenja", "Email", "Ime", "Prezime", "Tip", "TipClanarine" },
                values: new object[,]
                {
                    { 4, new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "marko.jovanovic@example.com", "Marko", "Jovanović", "Clan", "Premium" },
                    { 5, new DateTime(2025, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "ana.petrovic@example.com", "Ana", "Petrović", "Clan", "Osnovna" },
                    { 6, new DateTime(2025, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "nikola.ilic@example.com", "Nikola", "Ilić", "Clan", "Premium" },
                    { 7, new DateTime(2026, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "jelena.markovic@example.com", "Jelena", "Marković", "Clan", "Studentska" },
                    { 8, new DateTime(2026, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "stefan.djordjevic@example.com", "Stefan", "Đorđević", "Clan", "Premium" }
                });

            migrationBuilder.InsertData(
                table: "Treninzi",
                columns: new[] { "Id", "DatumIVreme", "Kapacitet", "Naziv", "TrajanjeMin", "TrenerId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 3, 7, 0, 0, 0, DateTimeKind.Unspecified), 15, "Jutarnja joga", 60, 1 },
                    { 2, new DateTime(2026, 12, 3, 18, 30, 0, 0, DateTimeKind.Unspecified), 10, "Funkcionalni trening", 45, 2 },
                    { 3, new DateTime(2026, 12, 4, 19, 0, 0, 0, DateTimeKind.Unspecified), 3, "Spinning", 45, 2 },
                    { 4, new DateTime(2026, 12, 7, 19, 30, 0, 0, DateTimeKind.Unspecified), 12, "Pilates", 60, 1 },
                    { 5, new DateTime(2026, 12, 8, 20, 0, 0, 0, DateTimeKind.Unspecified), 12, "Trening snage", 60, 3 },
                    { 6, new DateTime(2026, 12, 10, 18, 30, 0, 0, DateTimeKind.Unspecified), 8, "CrossFit", 60, 3 },
                    { 7, new DateTime(2026, 12, 9, 18, 0, 0, 0, DateTimeKind.Unspecified), 10, "HIIT", 40, 2 }
                });

            migrationBuilder.InsertData(
                table: "Rezervacije",
                columns: new[] { "ClanId", "TreningId", "DatumRezervacije", "Status" },
                values: new object[,]
                {
                    { 4, 2, new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aktivna" },
                    { 4, 3, new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aktivna" },
                    { 5, 1, new DateTime(2026, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Otkazana" },
                    { 5, 3, new DateTime(2026, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aktivna" },
                    { 6, 3, new DateTime(2026, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aktivna" },
                    { 6, 5, new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aktivna" },
                    { 7, 2, new DateTime(2026, 11, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aktivna" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Osobe_Email",
                table: "Osobe",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rezervacije_TreningId",
                table: "Rezervacije",
                column: "TreningId");

            migrationBuilder.CreateIndex(
                name: "IX_Treninzi_TrenerId",
                table: "Treninzi",
                column: "TrenerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Rezervacije");

            migrationBuilder.DropTable(
                name: "Treninzi");

            migrationBuilder.DropTable(
                name: "Osobe");
        }
    }
}
