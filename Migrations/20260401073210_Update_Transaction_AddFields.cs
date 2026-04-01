using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EWalletAPI.Migrations
{
    /// <inheritdoc />
    public partial class Update_Transaction_AddFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "status",
                table: "Transactions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "transactionType",
                table: "Transactions",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "status",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "transactionType",
                table: "Transactions");
        }
    }
}
