using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaxCRM.Migrations
{
    /// <inheritdoc />
    public partial class FixNoteRelationshipFinal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notes_Clients_ClientId1",
                table: "Notes");

            migrationBuilder.AlterColumn<int>(
                name: "ClientId1",
                table: "Notes",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 4, 21, 4, 42, 36, 789, DateTimeKind.Utc).AddTicks(7540));

            migrationBuilder.UpdateData(
                table: "TaxReturns",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "ExpectedCompletionDate" },
                values: new object[] { new DateTime(2026, 4, 21, 4, 42, 36, 793, DateTimeKind.Utc).AddTicks(9790), new DateTime(2026, 5, 20, 23, 42, 36, 790, DateTimeKind.Local).AddTicks(180) });

            migrationBuilder.AddForeignKey(
                name: "FK_Notes_Clients_ClientId1",
                table: "Notes",
                column: "ClientId1",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notes_Clients_ClientId1",
                table: "Notes");

            migrationBuilder.AlterColumn<int>(
                name: "ClientId1",
                table: "Notes",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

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

            migrationBuilder.AddForeignKey(
                name: "FK_Notes_Clients_ClientId1",
                table: "Notes",
                column: "ClientId1",
                principalTable: "Clients",
                principalColumn: "Id");
        }
    }
}
