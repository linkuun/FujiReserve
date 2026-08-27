using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FujiReserve.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAdminHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "UserId",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$12$6QDr.VEjEuETn3wwZ1X22.AJMIhM/X.4Zb8C6BTQGSnGs/rp5dzjS");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "UserId",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$12$eImiTXuWVxfM37uY4JANjQ==.TrI3w0XEFIdQMt.TQH9RBu8qOL6u");
        }
    }
}
