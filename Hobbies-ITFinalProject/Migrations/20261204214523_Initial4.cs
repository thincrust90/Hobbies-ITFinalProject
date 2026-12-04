using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hobbies_ITFinalProject.Migrations
{
    /// <inheritdoc />
    public partial class Initial4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 1,
                column: "Summary",
                value: "Nathan Drake's fourth adventure.");

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 3,
                column: "Slug",
                value: "final-fantasy-xv");

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Slug", "WhyWeLoveIt" },
                values: new object[] { "Black-myth-wukong", "Nice relaxed game with beautiful visuals. Great attention and effort put into the world design and Chinese mythology. Plenty of lore and information to read about in the game. Not a super hard game that gives a easy playthrough allowing the game to focus on storytelling and visuals. " });

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 1,
                column: "Comment",
                value: "Amazing visual storytelling and narrative.");

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 2,
                column: "Comment",
                value: "Fantastic world building and expansion within the Final Fantasy franchise.");

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 3,
                column: "Comment",
                value: "Great storytelling, would play again & again.");

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Comment", "Rating" },
                values: new object[] { "Great visuals and focus on culture!", 8 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 1,
                column: "Summary",
                value: "Nathan Drake & friends");

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 3,
                column: "Slug",
                value: "Final-Fantasy-XV");

            migrationBuilder.UpdateData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Slug", "WhyWeLoveIt" },
                values: new object[] { "Black-Myth-Wukong", "TODO" });

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 1,
                column: "Comment",
                value: "Placeholder");

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 2,
                column: "Comment",
                value: "Placeholder");

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 3,
                column: "Comment",
                value: "Placeholder");

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Comment", "Rating" },
                values: new object[] { "Placeholder", 7 });
        }
    }
}
