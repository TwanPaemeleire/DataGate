using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataGate.API.Migrations
{
    /// <inheritdoc />
    public partial class AddDataSubjectDetailsDOB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "DateOfBirth",
                table: "DataSubjects",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateOfBirth",
                table: "DataSubjects");
        }
    }
}
