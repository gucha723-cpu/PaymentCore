using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PaymentCore.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateLedgerEntryAccount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LedgerEntries_Accounts_AccountId",
                table: "LedgerEntries");

            migrationBuilder.RenameColumn(
                name: "AccountId",
                table: "LedgerEntries",
                newName: "BaseAccountId");

            migrationBuilder.RenameIndex(
                name: "IX_LedgerEntries_AccountId",
                table: "LedgerEntries",
                newName: "IX_LedgerEntries_BaseAccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_LedgerEntries_BaseAccounts_BaseAccountId",
                table: "LedgerEntries",
                column: "BaseAccountId",
                principalTable: "BaseAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LedgerEntries_BaseAccounts_BaseAccountId",
                table: "LedgerEntries");

            migrationBuilder.RenameColumn(
                name: "BaseAccountId",
                table: "LedgerEntries",
                newName: "AccountId");

            migrationBuilder.RenameIndex(
                name: "IX_LedgerEntries_BaseAccountId",
                table: "LedgerEntries",
                newName: "IX_LedgerEntries_AccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_LedgerEntries_Accounts_AccountId",
                table: "LedgerEntries",
                column: "AccountId",
                principalTable: "Accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
