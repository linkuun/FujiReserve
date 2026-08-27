using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FujiReserve.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppUsers",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppUsers", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "MenuCategories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsVisible = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MenuCategories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "RestaurantInfos",
                columns: table => new
                {
                    InfoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RestaurantName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    OpenTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    CloseTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    LogoUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    BannerUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RestaurantInfos", x => x.InfoId);
                });

            migrationBuilder.CreateTable(
                name: "Table",
                columns: table => new
                {
                    TableId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TableName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: false),
                    Floor = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    PositionX = table.Column<int>(type: "int", nullable: true),
                    PositionY = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Table", x => x.TableId);
                });

            migrationBuilder.CreateTable(
                name: "MenuItems",
                columns: table => new
                {
                    MenuItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    IsVisible = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MenuItems", x => x.MenuItemId);
                    table.ForeignKey(
                        name: "FK_MenuItems_MenuCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "MenuCategories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    BookingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TableId = table.Column<int>(type: "int", nullable: false),
                    CreatedByUserId = table.Column<int>(type: "int", nullable: true),
                    GuestName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GuestPhone = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    GuestEmail = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    BookingTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PartySize = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    BookingType = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CancelReason = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SeatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CheckedOutAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.BookingId);
                    table.ForeignKey(
                        name: "FK_Bookings_AppUsers_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "AppUsers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Bookings_Table_TableId",
                        column: x => x.TableId,
                        principalTable: "Table",
                        principalColumn: "TableId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BookingTables",
                columns: table => new
                {
                    BookingTableId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingId = table.Column<int>(type: "int", nullable: false),
                    TableId = table.Column<int>(type: "int", nullable: false),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookingTables", x => x.BookingTableId);
                    table.ForeignKey(
                        name: "FK_BookingTables_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "BookingId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BookingTables_Table_TableId",
                        column: x => x.TableId,
                        principalTable: "Table",
                        principalColumn: "TableId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NotificationLogs",
                columns: table => new
                {
                    LogId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingId = table.Column<int>(type: "int", nullable: false),
                    Channel = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    NotifType = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    Recipient = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    ErrorMessage = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SentAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotificationLogs", x => x.LogId);
                    table.ForeignKey(
                        name: "FK_NotificationLogs_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "BookingId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AppUsers",
                columns: new[] { "UserId", "CreatedAt", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[] { 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Restaurant Manager", true, "$2a$12$eImiTXuWVxfM37uY4JANjQ==.TrI3w0XEFIdQMt.TQH9RBu8qOL6u", "Manager", "admin" });

            migrationBuilder.InsertData(
                table: "MenuCategories",
                columns: new[] { "CategoryId", "CategoryName", "IsVisible", "SortOrder" },
                values: new object[,]
                {
                    { 1, "Khai vị", true, 1 },
                    { 2, "Sushi", true, 2 },
                    { 3, "Sashimi", true, 3 },
                    { 4, "Maki & Roll", true, 4 },
                    { 5, "Món nóng", true, 5 },
                    { 6, "Tráng miệng", true, 6 },
                    { 7, "Đồ uống", true, 7 }
                });

            migrationBuilder.InsertData(
                table: "RestaurantInfos",
                columns: new[] { "InfoId", "Address", "BannerUrl", "CloseTime", "Description", "LogoUrl", "OpenTime", "Phone", "RestaurantName", "UpdatedAt" },
                values: new object[] { 1, "123 Nguyễn Huệ, Quận 1, TP.HCM", null, new TimeOnly(23, 0, 0), "Nhà hàng Sushi & Sashimi phong cách Nhật Bản.", null, new TimeOnly(8, 0, 0), "02812345678", "Fuji Restaurant", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.InsertData(
                table: "Table",
                columns: new[] { "TableId", "Capacity", "Floor", "IsActive", "PositionX", "PositionY", "Status", "TableName" },
                values: new object[,]
                {
                    { 1, 2, 1, true, null, null, "Available", "T1-D01" },
                    { 2, 2, 1, true, null, null, "Available", "T1-D02" },
                    { 3, 2, 1, true, null, null, "Available", "T1-D03" },
                    { 4, 2, 1, true, null, null, "Available", "T1-D04" },
                    { 5, 2, 1, true, null, null, "Available", "T1-D05" },
                    { 6, 2, 1, true, null, null, "Available", "T1-D06" },
                    { 7, 2, 1, true, null, null, "Available", "T1-D07" },
                    { 8, 2, 1, true, null, null, "Available", "T1-D08" },
                    { 9, 2, 1, true, null, null, "Available", "T1-D09" },
                    { 10, 2, 1, true, null, null, "Available", "T1-D10" },
                    { 11, 4, 1, true, null, null, "Available", "T1-F1" },
                    { 12, 4, 1, true, null, null, "Available", "T1-F2" },
                    { 13, 4, 1, true, null, null, "Available", "T1-F3" },
                    { 14, 4, 1, true, null, null, "Available", "T1-F4" },
                    { 15, 6, 1, true, null, null, "Available", "T1-S1" },
                    { 16, 8, 1, true, null, null, "Available", "T1-E1" },
                    { 17, 2, 2, true, null, null, "Available", "T2-D01" },
                    { 18, 2, 2, true, null, null, "Available", "T2-D02" },
                    { 19, 2, 2, true, null, null, "Available", "T2-D03" },
                    { 20, 2, 2, true, null, null, "Available", "T2-D04" },
                    { 21, 2, 2, true, null, null, "Available", "T2-D05" },
                    { 22, 2, 2, true, null, null, "Available", "T2-D06" },
                    { 23, 2, 2, true, null, null, "Available", "T2-D07" },
                    { 24, 2, 2, true, null, null, "Available", "T2-D08" },
                    { 25, 2, 2, true, null, null, "Available", "T2-D09" },
                    { 26, 2, 2, true, null, null, "Available", "T2-D10" },
                    { 27, 4, 2, true, null, null, "Available", "T2-F1" },
                    { 28, 4, 2, true, null, null, "Available", "T2-F2" },
                    { 29, 4, 2, true, null, null, "Available", "T2-F3" },
                    { 30, 4, 2, true, null, null, "Available", "T2-F4" },
                    { 31, 6, 2, true, null, null, "Available", "T2-S1" },
                    { 32, 8, 2, true, null, null, "Available", "T2-E1" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppUsers_Username",
                table: "AppUsers",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_BookingTime",
                table: "Bookings",
                column: "BookingTime");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_CreatedByUserId",
                table: "Bookings",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_GuestPhone",
                table: "Bookings",
                column: "GuestPhone");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_Status",
                table: "Bookings",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_TableId",
                table: "Bookings",
                column: "TableId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingTables_BookingId_TableId",
                table: "BookingTables",
                columns: new[] { "BookingId", "TableId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BookingTables_TableId",
                table: "BookingTables",
                column: "TableId");

            migrationBuilder.CreateIndex(
                name: "IX_MenuCategories_CategoryName",
                table: "MenuCategories",
                column: "CategoryName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MenuItems_CategoryId_SortOrder",
                table: "MenuItems",
                columns: new[] { "CategoryId", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_NotificationLogs_BookingId_NotifType_Channel",
                table: "NotificationLogs",
                columns: new[] { "BookingId", "NotifType", "Channel" });

            migrationBuilder.CreateIndex(
                name: "IX_Table_TableName",
                table: "Table",
                column: "TableName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BookingTables");

            migrationBuilder.DropTable(
                name: "MenuItems");

            migrationBuilder.DropTable(
                name: "NotificationLogs");

            migrationBuilder.DropTable(
                name: "RestaurantInfos");

            migrationBuilder.DropTable(
                name: "MenuCategories");

            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "AppUsers");

            migrationBuilder.DropTable(
                name: "Table");
        }
    }
}
