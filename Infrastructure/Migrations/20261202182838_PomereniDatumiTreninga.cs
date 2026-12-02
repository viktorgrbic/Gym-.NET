using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PomereniDatumiTreninga : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Treninzi",
                keyColumn: "Id",
                keyValue: 1,
                column: "DatumIVreme",
                value: new DateTime(2027, 1, 14, 7, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Treninzi",
                keyColumn: "Id",
                keyValue: 2,
                column: "DatumIVreme",
                value: new DateTime(2027, 1, 14, 18, 30, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Treninzi",
                keyColumn: "Id",
                keyValue: 3,
                column: "DatumIVreme",
                value: new DateTime(2027, 1, 15, 19, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Treninzi",
                keyColumn: "Id",
                keyValue: 4,
                column: "DatumIVreme",
                value: new DateTime(2027, 1, 18, 19, 30, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Treninzi",
                keyColumn: "Id",
                keyValue: 5,
                column: "DatumIVreme",
                value: new DateTime(2027, 1, 19, 20, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Treninzi",
                keyColumn: "Id",
                keyValue: 6,
                column: "DatumIVreme",
                value: new DateTime(2027, 1, 21, 18, 30, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Treninzi",
                keyColumn: "Id",
                keyValue: 7,
                column: "DatumIVreme",
                value: new DateTime(2027, 1, 20, 18, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Treninzi",
                keyColumn: "Id",
                keyValue: 1,
                column: "DatumIVreme",
                value: new DateTime(2026, 12, 3, 7, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Treninzi",
                keyColumn: "Id",
                keyValue: 2,
                column: "DatumIVreme",
                value: new DateTime(2026, 12, 3, 18, 30, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Treninzi",
                keyColumn: "Id",
                keyValue: 3,
                column: "DatumIVreme",
                value: new DateTime(2026, 12, 4, 19, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Treninzi",
                keyColumn: "Id",
                keyValue: 4,
                column: "DatumIVreme",
                value: new DateTime(2026, 12, 7, 19, 30, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Treninzi",
                keyColumn: "Id",
                keyValue: 5,
                column: "DatumIVreme",
                value: new DateTime(2026, 12, 8, 20, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Treninzi",
                keyColumn: "Id",
                keyValue: 6,
                column: "DatumIVreme",
                value: new DateTime(2026, 12, 10, 18, 30, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Treninzi",
                keyColumn: "Id",
                keyValue: 7,
                column: "DatumIVreme",
                value: new DateTime(2026, 12, 9, 18, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
