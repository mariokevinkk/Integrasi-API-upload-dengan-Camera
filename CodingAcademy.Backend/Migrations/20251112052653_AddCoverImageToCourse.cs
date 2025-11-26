using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodingAcademy.Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddCoverImageToCourse : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CoverImage",
                table: "Courses",
                type: "TEXT",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 101,
                column: "CoverImage",
                value: null);

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 102,
                column: "CoverImage",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CoverImage",
                table: "Courses");
        }
    }
}
