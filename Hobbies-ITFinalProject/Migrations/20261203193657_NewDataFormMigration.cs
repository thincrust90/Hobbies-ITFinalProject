using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hobbies_ITFinalProject.Migrations
{
    /// <inheritdoc />
    public partial class NewDataFormMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 3,
                column: "Summary",
                value: "Platforms include: PlayStation 4, Xbox One and newer models. PC. ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 3,
                column: "Summary",
                value: "summary");
        }
    }
}
