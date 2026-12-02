using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hobbies_ITFinalProject.Migrations
{
    /// <inheritdoc />
    public partial class ReviewerPeoples : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Alex");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Teammate");
        }
    }
}
