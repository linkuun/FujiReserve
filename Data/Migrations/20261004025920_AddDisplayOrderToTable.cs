using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FujiReserve.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddDisplayOrderToTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DisplayOrder",
                table: "Table",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 1,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 2,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 3,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 4,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 5,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 6,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 7,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 8,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 9,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 10,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 11,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 12,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 13,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 14,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 15,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 16,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 17,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 18,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 19,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 20,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 21,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 22,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 23,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 24,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 25,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 26,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 27,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 28,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 29,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 30,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 31,
                column: "DisplayOrder",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Table",
                keyColumn: "TableId",
                keyValue: 32,
                column: "DisplayOrder",
                value: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DisplayOrder",
                table: "Table");
        }
    }
}
