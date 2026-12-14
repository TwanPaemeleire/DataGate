using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataGate.API.Migrations
{
    /// <inheritdoc />
    public partial class AddRequestDecisionFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DecidedAt",
                table: "RetrievalRequests",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DecisionComment",
                table: "RetrievalRequests",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "RevokedAt",
                table: "RetrievalRequests",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DecidedAt",
                table: "RetrievalRequests");

            migrationBuilder.DropColumn(
                name: "DecisionComment",
                table: "RetrievalRequests");

            migrationBuilder.DropColumn(
                name: "RevokedAt",
                table: "RetrievalRequests");
        }
    }
}
