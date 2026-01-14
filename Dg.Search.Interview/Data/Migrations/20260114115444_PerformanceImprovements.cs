using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dg.Search.Interview.Data.Migrations
{
    /// <inheritdoc />
    public partial class PerformanceImprovements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SearchableName",
                table: "Products",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Property_Id",
                table: "Property",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Property_Value_Id",
                table: "Property",
                column: "Value_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Products_SearchableName",
                table: "Products",
                column: "SearchableName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Property_Id",
                table: "Property");

            migrationBuilder.DropIndex(
                name: "IX_Property_Value_Id",
                table: "Property");

            migrationBuilder.DropIndex(
                name: "IX_Products_SearchableName",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "SearchableName",
                table: "Products");
        }
    }
}
