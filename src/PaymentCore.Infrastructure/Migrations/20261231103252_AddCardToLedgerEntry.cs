using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PaymentCore.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCardToLedgerEntry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CardId",
                table: "LedgerEntries",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LedgerEntries_CardId",
                table: "LedgerEntries",
                column: "CardId");

            migrationBuilder.AddForeignKey(
                name: "FK_LedgerEntries_Cards_CardId",
                table: "LedgerEntries",
                column: "CardId",
                principalTable: "Cards",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LedgerEntries_Cards_CardId",
                table: "LedgerEntries");

            migrationBuilder.DropIndex(
                name: "IX_LedgerEntries_CardId",
                table: "LedgerEntries");

            migrationBuilder.DropColumn(
                name: "CardId",
                table: "LedgerEntries");
        }
    }
}
