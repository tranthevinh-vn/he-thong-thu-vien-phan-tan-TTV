using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Library.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddBookMetadataShelvesAndUserRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Users",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "Users",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Reader");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "Reservations",
                type: "xid",
                rowVersion: true,
                nullable: false,
                defaultValue: 0u);

            migrationBuilder.AddColumn<string>(
                name: "CoverTheme",
                table: "Books",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "tech");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Books",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "PageCount",
                table: "Books",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PublishYear",
                table: "Books",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Publisher",
                table: "Books",
                type: "character varying(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "ShelfId",
                table: "Books",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "BookCopies",
                type: "xid",
                rowVersion: true,
                nullable: false,
                defaultValue: 0u);

            migrationBuilder.CreateTable(
                name: "Shelves",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    AreaCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Animal = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    IsRestocking = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shelves", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222201"),
                columns: new[] { "CoverTheme", "Description", "PageCount", "PublishYear", "Publisher", "ShelfId" },
                values: new object[] { "tech", "Giáo trình nhập môn lập trình C#: cú pháp, kiểu dữ liệu, hướng đối tượng và bài tập thực hành trên .NET.", 420, 2022, "NXB Bách khoa Hà Nội", new Guid("44444444-4444-4444-4444-444444444405") });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222202"),
                columns: new[] { "CoverTheme", "Description", "PageCount", "PublishYear", "Publisher", "ShelfId" },
                values: new object[] { "architecture", "Các mô hình kiến trúc phân tán, giao tiếp bất đồng bộ, nhất quán dữ liệu và thiết kế hệ thống chịu lỗi.", 380, 2023, "NXB Khoa học và Kỹ thuật", new Guid("44444444-4444-4444-4444-444444444405") });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222203"),
                columns: new[] { "CoverTheme", "Description", "PageCount", "PublishYear", "Publisher", "ShelfId" },
                values: new object[] { "data", "Mô hình quan hệ, chuẩn hóa, ngôn ngữ SQL và thiết kế cơ sở dữ liệu cho ứng dụng thực tế.", 350, 2021, "NXB Giáo dục", new Guid("44444444-4444-4444-4444-444444444405") });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222204"),
                columns: new[] { "CoverTheme", "Description", "PageCount", "PublishYear", "Publisher", "ShelfId" },
                values: new object[] { "network", "Nguyên lý mạng, mô hình TCP/IP, định tuyến, bảo mật và các giao thức phổ biến.", 400, 2020, "NXB Thông tin và Truyền thông", new Guid("44444444-4444-4444-4444-444444444405") });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222205"),
                columns: new[] { "CoverTheme", "Description", "PageCount", "PublishYear", "Publisher", "ShelfId" },
                values: new object[] { "ai", "Tổng quan trí tuệ nhân tạo, học máy, mạng nơ-ron và ứng dụng trong thực tiễn.", 460, 2024, "NXB Khoa học và Kỹ thuật", new Guid("44444444-4444-4444-4444-444444444405") });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222206"),
                columns: new[] { "CoverTheme", "Description", "PageCount", "PublishYear", "Publisher", "ShelfId" },
                values: new object[] { "math", "Logic, tập hợp, quan hệ, đồ thị và tổ hợp – nền tảng toán học cho khoa học máy tính.", 300, 2019, "NXB Giáo dục", new Guid("44444444-4444-4444-4444-444444444402") });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222207"),
                columns: new[] { "CoverTheme", "Description", "PageCount", "PublishYear", "Publisher", "ShelfId" },
                values: new object[] { "science", "Cơ học, nhiệt học, điện từ và quang học với ví dụ minh họa sinh động.", 320, 2018, "NXB Giáo dục", new Guid("44444444-4444-4444-4444-444444444402") });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222208"),
                columns: new[] { "CoverTheme", "Description", "PageCount", "PublishYear", "Publisher", "ShelfId" },
                values: new object[] { "economy", "Các khái niệm kinh tế vĩ mô, chính sách tài khóa, tiền tệ và mô hình tăng trưởng.", 280, 2022, "NXB Lao động", new Guid("44444444-4444-4444-4444-444444444403") });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222209"),
                columns: new[] { "CoverTheme", "Description", "PageCount", "PublishYear", "Publisher", "ShelfId" },
                values: new object[] { "architecture", "Tiến trình lịch sử Việt Nam từ thời dựng nước đến hiện đại, gắn với truyền thống yêu nước.", 520, 2017, "NXB Chính trị quốc gia", new Guid("44444444-4444-4444-4444-444444444404") });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222210"),
                columns: new[] { "CoverTheme", "Description", "PageCount", "PublishYear", "Publisher", "ShelfId" },
                values: new object[] { "network", "Mẫu câu giao tiếp theo tình huống, luyện nghe – nói và từ vựng thông dụng.", 240, 2023, "NXB Đại học Quốc gia", new Guid("44444444-4444-4444-4444-444444444403") });

            migrationBuilder.InsertData(
                table: "Shelves",
                columns: new[] { "Id", "Animal", "AreaCode", "Description", "IsRestocking", "Name" },
                values: new object[,]
                {
                    { new Guid("44444444-4444-4444-4444-444444444401"), "deer", "Khu A – Kệ VH01", "Tác phẩm văn học, truyện ngắn, thơ ca Việt Nam.", false, "Văn học Việt Nam" },
                    { new Guid("44444444-4444-4444-4444-444444444402"), "cat", "Khu B – Kệ KH02", "Toán, lý, hóa, sinh và sách tham khảo khoa học.", false, "Khoa học tự nhiên" },
                    { new Guid("44444444-4444-4444-4444-444444444403"), "fox", "Khu A – Kệ KN03", "Phát triển bản thân, giao tiếp, tài chính cá nhân.", true, "Kỹ năng sống" },
                    { new Guid("44444444-4444-4444-4444-444444444404"), "dolphin", "Khu C – Kệ BH04", "Sách về Chủ tịch Hồ Chí Minh, lịch sử và truyền thống cách mạng.", false, "Tủ sách Bác Hồ" },
                    { new Guid("44444444-4444-4444-4444-444444444405"), "bear", "Khu B – Kệ ST05", "Công nghệ, kỹ thuật, tin học và các dự án sáng tạo.", false, "STEM & Sáng tạo" },
                    { new Guid("44444444-4444-4444-4444-444444444406"), "lizard", "Khu C – Kệ NT06", "Hội họa, âm nhạc, thiết kế và mỹ thuật ứng dụng.", true, "Nghệ thuật" },
                    { new Guid("44444444-4444-4444-4444-444444444407"), "mouse", "Khu A – Kệ DN07", "Tiểu sử, câu chuyện về các danh nhân và nhà khoa học.", false, "Danh nhân thế giới" }
                });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111101"),
                columns: new[] { "IsActive", "Role" },
                values: new object[] { true, "Reader" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111102"),
                columns: new[] { "IsActive", "Role" },
                values: new object[] { true, "Reader" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111103"),
                columns: new[] { "IsActive", "Role" },
                values: new object[] { true, "Reader" });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "IsActive", "Name", "Role" },
                values: new object[] { new Guid("11111111-1111-1111-1111-111111111104"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin@example.com", true, "Quản trị viên", "Librarian" });

            migrationBuilder.CreateIndex(
                name: "IX_Books_Category",
                table: "Books",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_Books_ShelfId",
                table: "Books",
                column: "ShelfId");

            migrationBuilder.CreateIndex(
                name: "IX_Shelves_Name",
                table: "Shelves",
                column: "Name");

            migrationBuilder.AddForeignKey(
                name: "FK_Books_Shelves_ShelfId",
                table: "Books",
                column: "ShelfId",
                principalTable: "Shelves",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Books_Shelves_ShelfId",
                table: "Books");

            migrationBuilder.DropTable(
                name: "Shelves");

            migrationBuilder.DropIndex(
                name: "IX_Books_Category",
                table: "Books");

            migrationBuilder.DropIndex(
                name: "IX_Books_ShelfId",
                table: "Books");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111104"));

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Role",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "CoverTheme",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "PageCount",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "PublishYear",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "Publisher",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "ShelfId",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "BookCopies");
        }
    }
}
