using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EWalletAPI.Migrations
{
    /// <inheritdoc />
    public partial class Transaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "fromUserID",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "toUserId",
                table: "Transactions");

            migrationBuilder.AddColumn<Guid>(
                name: "fromWalletId",
                table: "Transactions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "toWalletId",
                table: "Transactions",
                type: "uniqueidentifier",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "fromWalletId",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "toWalletId",
                table: "Transactions");

            migrationBuilder.AddColumn<Guid>(
                name: "fromUserID",
                table: "Transactions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "toUserId",
                table: "Transactions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
        }
    }
}
