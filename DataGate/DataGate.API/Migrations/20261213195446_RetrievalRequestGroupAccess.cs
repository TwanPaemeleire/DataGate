using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataGate.API.Migrations
{
    /// <inheritdoc />
    public partial class RetrievalRequestGroupAccess : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RetrievalRequestItems");

            migrationBuilder.DropColumn(
                name: "Purpose",
                table: "RetrievalRequests");

            migrationBuilder.AddColumn<Guid>(
                name: "GroupId",
                table: "RetrievalRequests",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_RetrievalRequests_GroupId",
                table: "RetrievalRequests",
                column: "GroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_RetrievalRequests_Groups_GroupId",
                table: "RetrievalRequests",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RetrievalRequests_Groups_GroupId",
                table: "RetrievalRequests");

            migrationBuilder.DropIndex(
                name: "IX_RetrievalRequests_GroupId",
                table: "RetrievalRequests");

            migrationBuilder.DropColumn(
                name: "GroupId",
                table: "RetrievalRequests");

            migrationBuilder.AddColumn<string>(
                name: "Purpose",
                table: "RetrievalRequests",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "RetrievalRequestItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DataSubjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    RetrievalRequestId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RetrievalRequestItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RetrievalRequestItems_DataSubjects_DataSubjectId",
                        column: x => x.DataSubjectId,
                        principalTable: "DataSubjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RetrievalRequestItems_RetrievalRequests_RetrievalRequestId",
                        column: x => x.RetrievalRequestId,
                        principalTable: "RetrievalRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RetrievalRequestItems_DataSubjectId",
                table: "RetrievalRequestItems",
                column: "DataSubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_RetrievalRequestItems_RetrievalRequestId",
                table: "RetrievalRequestItems",
                column: "RetrievalRequestId");
        }
    }
}
