using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FujiReserve.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddStaffAccount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "UserId",
                keyValue: 2,
                column: "PasswordHash",
                value: "$2a$12$Jk1Q0DfOeNTBW/Hho6VL7uzt9z79eKHwpTS094oktNyOIIoRZZGBa");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "UserId",
                keyValue: 2,
                column: "PasswordHash",
                value: "$2a$12$PLACEHOLDER_REPLACE_WITH_BCRYPT");
        }
    }
}
