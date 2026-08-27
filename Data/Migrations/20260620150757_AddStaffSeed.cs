using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FujiReserve.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddStaffSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AppUsers",
                columns: new[] { "UserId", "CreatedAt", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[] { 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nhân viên lễ tân", true, "$2a$12$PLACEHOLDER_REPLACE_WITH_BCRYPT", "Staff", "staff01" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AppUsers",
                keyColumn: "UserId",
                keyValue: 2);
        }
    }
}
