using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataGate.API.Migrations
{
    /// <inheritdoc />
    public partial class AddDataSubjectDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AdditionalInfo",
                table: "DataSubjects",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdditionalInfo",
                table: "DataSubjects");
        }
    }
}
