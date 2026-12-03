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
                table: "Developers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Country", "Name" },
                values: new object[] { "USA", "Naughty Dog" });

            migrationBuilder.InsertData(
                table: "Developers",
                columns: new[] { "Id", "Country", "Name" },
                values: new object[] { 2, "USA", "AdHoc Studio" });

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ReleaseYear", "Slug", "Summary", "Title", "WhyWeLoveIt" },
                values: new object[] { 2016, "uncharted-4", "Nathan Drake & friends", "Uncharted 4", "It's amazing, great visuals, ahead of its time." });

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ReleaseYear", "Slug", "Summary", "Title", "WhyWeLoveIt" },
                values: new object[] { 2025, "dispatch", "2D style art game , inspired by talltale's story-based gameplay", "Dispatch", "Amazing." });

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ReleaseYear", "Slug", "Title", "WhyWeLoveIt" },
                values: new object[] { 2016, "Final-Fantasy-XV", "Final Fantasy XV", "Great story in line with the Final Fantasy series. Great world building, character design, and gameplay. The chapters are split upwell and each section of the game feels unique, important, and transitions well from the previous one. The graphics, environments, and places you find yourself in the game are also diverse and well designed for their time." });

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ReleaseYear", "Slug", "Title" },
                values: new object[] { 2024, "Black-Myth-Wukong", "Black Myth: Wukong" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Developers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.UpdateData(
                table: "Developers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Country", "Name" },
                values: new object[] { "Country", "Dev" });

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ReleaseYear", "Slug", "Summary", "Title", "WhyWeLoveIt" },
                values: new object[] { 2019, "link1", "sumamry", "title", "TODO" });

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ReleaseYear", "Slug", "Summary", "Title", "WhyWeLoveIt" },
                values: new object[] { 2019, "link2", "summary", "title", "TODO" });

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ReleaseYear", "Slug", "Title", "WhyWeLoveIt" },
                values: new object[] { 2017, "link3", "title", "TODO" });

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ReleaseYear", "Slug", "Title" },
                values: new object[] { 2011, "game4-link", "Game4" });
        }
    }
}
