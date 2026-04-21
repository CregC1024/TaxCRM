using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaxCRM.Migrations
{
    /// <inheritdoc />
    public partial class FixNoteRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 21, 4, 42, 18, 373, DateTimeKind.Utc).AddTicks(4020));

            migrationBuilder.UpdateData(
                table: "TaxReturns",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "ExpectedCompletionDate" },
                values: new object[] { new DateTime(2026, 4, 21, 4, 42, 18, 377, DateTimeKind.Utc).AddTicks(6830), new DateTime(2026, 5, 20, 23, 42, 18, 373, DateTimeKind.Local).AddTicks(6550) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 21, 4, 41, 48, 437, DateTimeKind.Utc).AddTicks(8910));

            migrationBuilder.UpdateData(
                table: "TaxReturns",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "ExpectedCompletionDate" },
                values: new object[] { new DateTime(2026, 4, 21, 4, 41, 48, 442, DateTimeKind.Utc).AddTicks(820), new DateTime(2026, 5, 20, 23, 41, 48, 438, DateTimeKind.Local).AddTicks(1580) });
        }
    }
}
