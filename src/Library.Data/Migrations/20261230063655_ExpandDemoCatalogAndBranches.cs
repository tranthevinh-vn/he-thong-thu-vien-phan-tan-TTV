using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Library.Data.Migrations
{
    /// <inheritdoc />
    public partial class ExpandDemoCatalogAndBranches : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Branches",
                columns: new[] { "Id", "Address", "Code", "CreatedAt", "IsActive", "Name", "Phone" },
                values: new object[,]
                {
                    { new Guid("55555555-5555-5555-5555-555555555502"), "Số 2 Phố Huế, Hà Nội", "CS2", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Chi nhánh Cơ sở 2", "024 3869 5678" },
                    { new Guid("55555555-5555-5555-5555-555555555503"), "Số 3 Nguyễn Trãi, Hà Nội", "CS3", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Chi nhánh Cơ sở 3", "024 3869 9012" }
                });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000100000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555502"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000100000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555503"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000200000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555502"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000200000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555503"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000300000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555502"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000300000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555503"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000400000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555502"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000400000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555503"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000500000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555502"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000500000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555503"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000600000002"),
                columns: new[] { "BranchId", "Status" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555502"), "Borrowed" });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000600000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555503"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000700000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555502"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000700000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555503"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000800000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555502"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000800000003"),
                columns: new[] { "BranchId", "Status" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555503"), "Reserved" });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000900000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555502"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000900000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555503"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001000000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555502"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001000000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555503"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001100000002"),
                columns: new[] { "BranchId", "Status" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555502"), "Borrowed" });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001100000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555503"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001200000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555502"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001200000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555503"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001300000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555502"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001300000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555503"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001400000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555502"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001400000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555503"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001500000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555502"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001500000003"),
                columns: new[] { "BranchId", "Status" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555503"), "Reserved" });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001600000002"),
                columns: new[] { "BranchId", "Status" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555502"), "Borrowed" });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001600000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555503"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001700000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555502"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001700000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555503"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001800000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555502"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001800000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555503"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001900000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555502"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001900000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555503"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002000000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555502"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002000000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555503"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002100000002"),
                columns: new[] { "BranchId", "Status" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555502"), "Borrowed" });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002100000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555503"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002200000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555502"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002200000003"),
                columns: new[] { "BranchId", "Status" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555503"), "Reserved" });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002300000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555502"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002300000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555503"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002400000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555502"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002400000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555503"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002500000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555502"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002500000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555503"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002600000002"),
                columns: new[] { "BranchId", "Status" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555502"), "Borrowed" });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002600000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555503"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002700000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555502"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002700000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555503"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002800000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555502"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002800000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555503"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002900000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555502"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002900000003"),
                columns: new[] { "BranchId", "Status" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555503"), "Reserved" });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003000000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555502"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003000000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555503"));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222201"),
                columns: new[] { "Category", "CreatedAt", "Description", "IsFeatured", "Publisher", "Title" },
                values: new object[] { "Văn học", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Tập truyện ngắn tiêu biểu của Nam Cao về người nông dân bị tha hóa trong xã hội cũ, nổi bật với bi kịch Chí Phèo và khát vọng làm người lương thiện.", true, "NXB Văn học", "Chí Phèo" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222202"),
                columns: new[] { "Author", "Category", "CreatedAt", "Description", "Publisher", "Title" },
                values: new object[] { "Tô Hoài", "Văn học", new DateTime(2026, 1, 4, 0, 0, 0, 0, DateTimeKind.Utc), "Truyện đồng thoại kinh điển của Tô Hoài kể về hành trình phiêu lưu của Dế Mèn qua thế giới loài vật, gửi gắm bài học về lòng nhân ái và lý tưởng sống.", "NXB Kim Đồng", "Dế Mèn phiêu lưu ký" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222203"),
                columns: new[] { "Author", "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Nguyễn Du", "Văn học", new DateTime(2026, 1, 7, 0, 0, 0, 0, DateTimeKind.Utc), "Kiệt tác thơ Nôm của Nguyễn Du xoay quanh cuộc đời Thúy Kiều, phản ánh thân phận con người và khát vọng công lý, tình yêu, tự do.", "Truyện Kiều (The Tale of Kiều)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222204"),
                columns: new[] { "Author", "Category", "CreatedAt", "Description", "Publisher", "Title" },
                values: new object[] { "Nguyễn Nhật Ánh", "Văn học", new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Utc), "Tiểu thuyết tuổi thơ của Nguyễn Nhật Ánh về làng quê nghèo, tình anh em và những rung động đầu đời trong trẻo.", "NXB Trẻ", "Tôi thấy hoa vàng trên cỏ xanh" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222205"),
                columns: new[] { "Author", "Category", "CreatedAt", "Description", "IsFeatured", "Publisher", "Title" },
                values: new object[] { "Nguyễn Nhật Ánh", "Văn học", new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Utc), "Tiểu thuyết Nguyễn Nhật Ánh về mối tình đơn phương của Ngạn dành cho Hà Lan, gắn với một làng quê và tuổi trẻ nhiều tiếc nuối.", true, "NXB Trẻ", "Mắt biếc" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222206"),
                columns: new[] { "Author", "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Nguyễn Nhật Ánh", "Văn học", new DateTime(2026, 1, 16, 0, 0, 0, 0, DateTimeKind.Utc), "Tác phẩm Nguyễn Nhật Ánh kể về nhóm bạn nhỏ mong lớn lên, rồi khi lớn lại muốn trở về tuổi thơ hồn nhiên.", "Cho tôi xin một vé đi tuổi thơ (Ticket to Childhood)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222207"),
                columns: new[] { "Category", "CreatedAt", "Description" },
                values: new object[] { "Lịch sử", new DateTime(2026, 1, 19, 0, 0, 0, 0, DateTimeKind.Utc), "Tiểu sử của William J. Duiker về Chủ tịch Hồ Chí Minh, dựa trên nhiều nguồn tư liệu quốc tế, từ tuổi thơ đến vai trò lãnh đạo cách mạng Việt Nam." });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222208"),
                columns: new[] { "Category", "CreatedAt", "Description" },
                values: new object[] { "Lịch sử", new DateTime(2026, 1, 22, 0, 0, 0, 0, DateTimeKind.Utc), "Nghiên cứu tiểu sử của Pierre Brocheux, khắc họa Hồ Chí Minh trong bối cảnh lịch sử Việt Nam và phong trào cộng sản quốc tế thế kỷ XX." });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222209"),
                columns: new[] { "Author", "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Hồ Chí Minh", "Lịch sử", new DateTime(2026, 1, 25, 0, 0, 0, 0, DateTimeKind.Utc), "Tập thơ Nhật ký trong tù của Hồ Chí Minh, được sáng tác trong thời gian bị giam giữ tại Trung Quốc, thể hiện tinh thần kiên cường và tình yêu thiên nhiên.", "Nhật ký trong tù (Prison Diary)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222210"),
                columns: new[] { "Category", "CreatedAt", "Description", "IsFeatured" },
                values: new object[] { "Lịch sử", new DateTime(2026, 1, 28, 0, 0, 0, 0, DateTimeKind.Utc), "Công trình của Sophie Quinn-Judge tập trung vào giai đoạn 1919–1941, góp phần làm rõ những năm ít được biết đến trong cuộc đời Hồ Chí Minh.", true });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222211"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Khoa học tự nhiên", new DateTime(2026, 1, 31, 0, 0, 0, 0, DateTimeKind.Utc), "Tác phẩm phổ biến khoa học của Stephen Hawking về vũ trụ học, hố đen, thời gian và nguồn gốc vũ trụ.", "Lược sử thời gian (A Brief History of Time)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222212"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Khoa học tự nhiên", new DateTime(2026, 2, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Tác phẩm nền tảng của Charles Darwin trình bày thuyết chọn lọc tự nhiên và cách các loài tiến hóa qua thời gian.", "Nguồn gốc các loài (On the Origin of Species)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222213"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Khoa học tự nhiên", new DateTime(2026, 2, 6, 0, 0, 0, 0, DateTimeKind.Utc), "Bill Bryson dẫn người đọc qua những câu hỏi lớn của khoa học, từ Vụ nổ lớn đến sự sống, bằng lối kể chuyện dí dỏm, dễ hiểu.", "Lược sử vạn vật (A Short History of Nearly Everything)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222214"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Khoa học tự nhiên", new DateTime(2026, 2, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Cuốn sách của Carl Sagan đưa độc giả khám phá vũ trụ, sự sống và vị trí của con người trong dòng chảy tiến hóa tri thức.", "Vũ trụ (Cosmos)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222215"),
                columns: new[] { "Category", "CreatedAt", "Description", "IsFeatured", "Title" },
                values: new object[] { "Kỹ năng sống", new DateTime(2026, 2, 12, 0, 0, 0, 0, DateTimeKind.Utc), "Sách kỹ năng kinh điển của Dale Carnegie về giao tiếp, ứng xử, xây dựng quan hệ và ảnh hưởng tích cực đến người khác.", true, "Đắc nhân tâm (How to Win Friends and Influence People)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222216"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Kỹ năng sống", new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Sean Covey chuyển hóa 7 thói quen thành đạt thành lời khuyên gần gũi cho tuổi teen về học tập, quan hệ và định hướng tương lai.", "7 thói quen của bạn trẻ thành đạt (The 7 Habits of Highly Effective Teens)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222217"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Kỹ năng sống", new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Utc), "Robert Kiyosaki kể câu chuyện hai người cha với hai cách nhìn về tiền bạc, nhấn mạnh giáo dục tài chính và tư duy đầu tư.", "Cha giàu cha nghèo (Rich Dad Poor Dad)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222218"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Kỹ năng sống", new DateTime(2026, 2, 21, 0, 0, 0, 0, DateTimeKind.Utc), "James Clear trình bày phương pháp xây dựng thói quen tốt và loại bỏ thói quen xấu bằng những thay đổi nhỏ, có hệ thống.", "Thay đổi tí hon, hiệu quả bất ngờ (Atomic Habits)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222219"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Công nghệ thông tin", new DateTime(2026, 2, 24, 0, 0, 0, 0, DateTimeKind.Utc), "Robert C. Martin chia sẻ nguyên tắc viết mã nguồn dễ đọc, dễ bảo trì, kèm nhiều ví dụ refactoring thực tế.", "Clean Code – Mã sạch và nghệ thuật phát triển phần mềm" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222220"),
                columns: new[] { "Category", "CreatedAt", "Description", "IsFeatured", "Title" },
                values: new object[] { "Công nghệ thông tin", new DateTime(2026, 2, 27, 0, 0, 0, 0, DateTimeKind.Utc), "Andrew Hunt và David Thomas đúc kết thói quen, nguyên lý và công cụ giúp lập trình viên làm việc chuyên nghiệp, thích ứng nhanh.", true, "Lập trình viên chuyên nghiệp (The Pragmatic Programmer)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222221"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Công nghệ thông tin", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Nhóm GoF giới thiệu 23 mẫu thiết kế hướng đối tượng kinh điển, cách áp dụng và đánh đổi khi xây dựng phần mềm.", "Design Patterns – Những mẫu thiết kế hướng đối tượng" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Công nghệ thông tin", new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Utc), "Giáo trình thuật toán toàn diện của CLRS, trình bày nền tảng lý thuyết và nhiều thuật toán quan trọng kèm phân tích độ phức tạp.", "Cấu trúc dữ liệu và giải thuật (Introduction to Algorithms)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222223"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Công nghệ thông tin", new DateTime(2026, 3, 8, 0, 0, 0, 0, DateTimeKind.Utc), "Gene Kim và cộng sự kể câu chuyện về một doanh nghiệp đang gặp khủng hoảng IT, qua đó minh họa DevOps, Lean và quản trị luồng công việc.", "Dự án Phượng Hoàng (The Phoenix Project)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222224"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Nghệ thuật", new DateTime(2026, 3, 11, 0, 0, 0, 0, DateTimeKind.Utc), "Tác phẩm kinh điển của E. H. Gombrich về lịch sử nghệ thuật thế giới, từ tranh hang động đến nghệ thuật hiện đại.", "Câu chuyện nghệ thuật (The Story of Art)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222225"),
                columns: new[] { "Category", "CreatedAt", "Description", "IsFeatured", "Title" },
                values: new object[] { "Nghệ thuật", new DateTime(2026, 3, 14, 0, 0, 0, 0, DateTimeKind.Utc), "James Gurney hướng dẫn họa sĩ quan sát và sử dụng màu sắc, ánh sáng trong vẽ tranh thực tế và minh họa.", true, "Màu sắc và ánh sáng (Color and Light)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222226"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Nghệ thuật", new DateTime(2026, 3, 17, 0, 0, 0, 0, DateTimeKind.Utc), "John Berger phân tích cách con người nhìn và cảm nhận hình ảnh, mối quan hệ giữa nghệ thuật, quảng cáo và quyền lực.", "Cách nhìn sự vật (Ways of Seeing)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222227"),
                columns: new[] { "Category", "CreatedAt", "Description" },
                values: new object[] { "Danh nhân", new DateTime(2026, 3, 20, 0, 0, 0, 0, DateTimeKind.Utc), "Tiểu sử Steve Jobs của Walter Isaacson dựa trên nhiều cuộc phỏng vấn, tái hiện con người và di sản của nhà đồng sáng lập Apple." });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222228"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Danh nhân", new DateTime(2026, 3, 23, 0, 0, 0, 0, DateTimeKind.Utc), "Walter Isaacson kể về cuộc đời Albert Einstein, từ những năm thiên tài vật lý đến vai trò công dân và nhà hoạt động hòa bình.", "Einstein: Cuộc đời và vũ trụ (Einstein: His Life and Universe)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222229"),
                columns: new[] { "Category", "CreatedAt", "Description" },
                values: new object[] { "Danh nhân", new DateTime(2026, 3, 26, 0, 0, 0, 0, DateTimeKind.Utc), "Tiểu sử của Walter Isaacson về Leonardo da Vinci, người nghệ sĩ – nhà phát minh – nhà khoa học với trí tò mò bất tận." });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222230"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Danh nhân", new DateTime(2026, 3, 29, 0, 0, 0, 0, DateTimeKind.Utc), "Tiểu sử của Susan Quinn về Marie Curie, nhà khoa học tiên phong với hai giải Nobel và cuộc đời nghiên cứu phóng xạ đầy thử thách.", "Marie Curie: Một cuộc đời (Marie Curie: A Life)" });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "Category", "CoverImageUrl", "CoverTheme", "CreatedAt", "Description", "IsArchived", "Isbn", "PageCount", "PreviewPdfUrl", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[,]
                {
                    { new Guid("22222222-2222-2222-2222-000000000231"), "Vũ Trọng Phụng", "Văn học", null, "architecture", new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Số đỏ của Vũ Trọng Phụng là đầu sách tiêu biểu thuộc nhóm Văn học, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000000", 320, null, 2018, "NXB Văn học", new Guid("44444444-4444-4444-4444-444444444401"), "Số đỏ" },
                    { new Guid("22222222-2222-2222-2222-000000000232"), "Ngô Tất Tố", "Văn học", null, "economy", new DateTime(2026, 4, 4, 0, 0, 0, 0, DateTimeKind.Utc), "Tắt đèn của Ngô Tất Tố là đầu sách tiêu biểu thuộc nhóm Văn học, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000017", 280, null, 2019, "NXB Văn học", new Guid("44444444-4444-4444-4444-444444444401"), "Tắt đèn" }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "Category", "CoverImageUrl", "CoverTheme", "CreatedAt", "Description", "IsArchived", "IsFeatured", "Isbn", "PageCount", "PreviewPdfUrl", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[] { new Guid("22222222-2222-2222-2222-000000000233"), "Nam Cao", "Văn học", null, "science", new DateTime(2026, 4, 7, 0, 0, 0, 0, DateTimeKind.Utc), "Lão Hạc của Nam Cao là đầu sách tiêu biểu thuộc nhóm Văn học, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, true, "9786042000024", 240, null, 2020, "NXB Văn học", new Guid("44444444-4444-4444-4444-444444444401"), "Lão Hạc" });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "Category", "CoverImageUrl", "CoverTheme", "CreatedAt", "Description", "IsArchived", "Isbn", "PageCount", "PreviewPdfUrl", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[,]
                {
                    { new Guid("22222222-2222-2222-2222-000000000234"), "Kim Lân", "Văn học", null, "tech", new DateTime(2026, 4, 10, 0, 0, 0, 0, DateTimeKind.Utc), "Vợ nhặt của Kim Lân là đầu sách tiêu biểu thuộc nhóm Văn học, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000031", 210, null, 2017, "NXB Văn học", new Guid("44444444-4444-4444-4444-444444444401"), "Vợ nhặt" },
                    { new Guid("22222222-2222-2222-2222-000000000235"), "Nguyễn Minh Châu", "Văn học", null, "architecture", new DateTime(2026, 4, 13, 0, 0, 0, 0, DateTimeKind.Utc), "Truyện ngắn Nguyễn Minh Châu của Nguyễn Minh Châu là đầu sách tiêu biểu thuộc nhóm Văn học, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000048", 350, null, 2016, "NXB Giáo dục", new Guid("44444444-4444-4444-4444-444444444401"), "Truyện ngắn Nguyễn Minh Châu" },
                    { new Guid("22222222-2222-2222-2222-000000000236"), "Nguyễn Tuân", "Văn học", null, "economy", new DateTime(2026, 4, 16, 0, 0, 0, 0, DateTimeKind.Utc), "Người lái đò sông Đà của Nguyễn Tuân là đầu sách tiêu biểu thuộc nhóm Văn học, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000055", 250, null, 2020, "NXB Văn học", new Guid("44444444-4444-4444-4444-444444444401"), "Người lái đò sông Đà" },
                    { new Guid("22222222-2222-2222-2222-000000000237"), "Thạch Lam", "Văn học", null, "science", new DateTime(2026, 4, 19, 0, 0, 0, 0, DateTimeKind.Utc), "Gió lạnh đầu mùa của Thạch Lam là đầu sách tiêu biểu thuộc nhóm Văn học, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000062", 230, null, 2018, "NXB Hội Nhà văn", new Guid("44444444-4444-4444-4444-444444444401"), "Gió lạnh đầu mùa" },
                    { new Guid("22222222-2222-2222-2222-000000000238"), "Bảo Ninh", "Văn học", null, "tech", new DateTime(2026, 4, 22, 0, 0, 0, 0, DateTimeKind.Utc), "Nỗi buồn chiến tranh của Bảo Ninh là đầu sách tiêu biểu thuộc nhóm Văn học, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000079", 412, null, 2019, "NXB Trẻ", new Guid("44444444-4444-4444-4444-444444444401"), "Nỗi buồn chiến tranh" },
                    { new Guid("22222222-2222-2222-2222-000000000239"), "Thạch Lam", "Văn học", null, "architecture", new DateTime(2026, 4, 25, 0, 0, 0, 0, DateTimeKind.Utc), "Hà Nội băm sáu phố phường của Thạch Lam là đầu sách tiêu biểu thuộc nhóm Văn học, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000086", 220, null, 2016, "NXB Hội Nhà văn", new Guid("44444444-4444-4444-4444-444444444401"), "Hà Nội băm sáu phố phường" },
                    { new Guid("22222222-2222-2222-2222-000000000240"), "Nguyễn Tuân", "Văn học", null, "economy", new DateTime(2026, 4, 28, 0, 0, 0, 0, DateTimeKind.Utc), "Tùy bút Nguyễn Tuân của Nguyễn Tuân là đầu sách tiêu biểu thuộc nhóm Văn học, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000093", 300, null, 2015, "NXB Văn học", new Guid("44444444-4444-4444-4444-444444444401"), "Tùy bút Nguyễn Tuân" },
                    { new Guid("22222222-2222-2222-2222-000000000241"), "Stephen Hawking", "Khoa học tự nhiên", null, "science", new DateTime(2026, 5, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Vũ trụ trong vỏ hạt dẻ của Stephen Hawking là đầu sách tiêu biểu thuộc nhóm Khoa học tự nhiên, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000109", 320, null, 2019, "NXB Trẻ", new Guid("44444444-4444-4444-4444-444444444402"), "Vũ trụ trong vỏ hạt dẻ" },
                    { new Guid("22222222-2222-2222-2222-000000000242"), "Yuval Noah Harari", "Khoa học tự nhiên", null, "tech", new DateTime(2026, 5, 4, 0, 0, 0, 0, DateTimeKind.Utc), "Sapiens: Lược sử loài người của Yuval Noah Harari là đầu sách tiêu biểu thuộc nhóm Khoa học tự nhiên, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000116", 560, null, 2020, "NXB Thế giới", new Guid("44444444-4444-4444-4444-444444444402"), "Sapiens: Lược sử loài người" }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "Category", "CoverImageUrl", "CoverTheme", "CreatedAt", "Description", "IsArchived", "IsFeatured", "Isbn", "PageCount", "PreviewPdfUrl", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[] { new Guid("22222222-2222-2222-2222-000000000243"), "Charles Darwin", "Khoa học tự nhiên", null, "architecture", new DateTime(2026, 5, 7, 0, 0, 0, 0, DateTimeKind.Utc), "Nguồn gốc các loài của Charles Darwin là đầu sách tiêu biểu thuộc nhóm Khoa học tự nhiên, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, true, "9786042000123", 520, null, 2018, "NXB Tri thức", new Guid("44444444-4444-4444-4444-444444444402"), "Nguồn gốc các loài" });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "Category", "CoverImageUrl", "CoverTheme", "CreatedAt", "Description", "IsArchived", "Isbn", "PageCount", "PreviewPdfUrl", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[,]
                {
                    { new Guid("22222222-2222-2222-2222-000000000244"), "Nhiều tác giả", "Khoa học tự nhiên", null, "economy", new DateTime(2026, 5, 10, 0, 0, 0, 0, DateTimeKind.Utc), "Hóa học vui của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Khoa học tự nhiên, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000130", 280, null, 2017, "NXB Giáo dục", new Guid("44444444-4444-4444-4444-444444444402"), "Hóa học vui" },
                    { new Guid("22222222-2222-2222-2222-000000000245"), "Nhiều tác giả", "Khoa học tự nhiên", null, "science", new DateTime(2026, 5, 13, 0, 0, 0, 0, DateTimeKind.Utc), "Vật lý lượng tử cho người bận rộn của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Khoa học tự nhiên, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000147", 300, null, 2021, "NXB Tri thức", new Guid("44444444-4444-4444-4444-444444444402"), "Vật lý lượng tử cho người bận rộn" },
                    { new Guid("22222222-2222-2222-2222-000000000246"), "Nhiều tác giả", "Khoa học tự nhiên", null, "tech", new DateTime(2026, 5, 16, 0, 0, 0, 0, DateTimeKind.Utc), "Thế giới vi mô của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Khoa học tự nhiên, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000154", 260, null, 2020, "NXB Khoa học tự nhiên", new Guid("44444444-4444-4444-4444-444444444402"), "Thế giới vi mô" },
                    { new Guid("22222222-2222-2222-2222-000000000247"), "Nhiều tác giả", "Khoa học tự nhiên", null, "architecture", new DateTime(2026, 5, 19, 0, 0, 0, 0, DateTimeKind.Utc), "Toán học và trí tưởng tượng của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Khoa học tự nhiên, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000161", 340, null, 2019, "NXB Giáo dục", new Guid("44444444-4444-4444-4444-444444444402"), "Toán học và trí tưởng tượng" },
                    { new Guid("22222222-2222-2222-2222-000000000248"), "Nhiều tác giả", "Khoa học tự nhiên", null, "economy", new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Utc), "Địa chất học đại cương của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Khoa học tự nhiên, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000178", 420, null, 2018, "NXB Đại học Quốc gia", new Guid("44444444-4444-4444-4444-444444444402"), "Địa chất học đại cương" },
                    { new Guid("22222222-2222-2222-2222-000000000249"), "Nhiều tác giả", "Khoa học tự nhiên", null, "science", new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Utc), "Sinh thái học và môi trường của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Khoa học tự nhiên, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000185", 390, null, 2022, "NXB Khoa học tự nhiên", new Guid("44444444-4444-4444-4444-444444444402"), "Sinh thái học và môi trường" },
                    { new Guid("22222222-2222-2222-2222-000000000250"), "Nhiều tác giả", "Khoa học tự nhiên", null, "tech", new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Utc), "Thiên văn học quan sát của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Khoa học tự nhiên, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000192", 360, null, 2021, "NXB Tri thức", new Guid("44444444-4444-4444-4444-444444444402"), "Thiên văn học quan sát" },
                    { new Guid("22222222-2222-2222-2222-000000000251"), "Daniel Kahneman", "Kỹ năng sống", null, "architecture", new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Utc), "Tư duy nhanh và chậm của Daniel Kahneman là đầu sách tiêu biểu thuộc nhóm Kỹ năng sống, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000208", 620, null, 2019, "NXB Thế giới", new Guid("44444444-4444-4444-4444-444444444403"), "Tư duy nhanh và chậm" },
                    { new Guid("22222222-2222-2222-2222-000000000252"), "Charles Duhigg", "Kỹ năng sống", null, "economy", new DateTime(2026, 6, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Sức mạnh của thói quen của Charles Duhigg là đầu sách tiêu biểu thuộc nhóm Kỹ năng sống, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000215", 450, null, 2018, "NXB Lao động", new Guid("44444444-4444-4444-4444-444444444403"), "Sức mạnh của thói quen" },
                    { new Guid("22222222-2222-2222-2222-000000000253"), "Ichiro Kishimi", "Kỹ năng sống", null, "science", new DateTime(2026, 6, 6, 0, 0, 0, 0, DateTimeKind.Utc), "Dám bị ghét của Ichiro Kishimi là đầu sách tiêu biểu thuộc nhóm Kỹ năng sống, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000222", 360, null, 2020, "NXB Dân trí", new Guid("44444444-4444-4444-4444-444444444403"), "Dám bị ghét" }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "Category", "CoverImageUrl", "CoverTheme", "CreatedAt", "Description", "IsArchived", "IsFeatured", "Isbn", "PageCount", "PreviewPdfUrl", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[] { new Guid("22222222-2222-2222-2222-000000000254"), "Angela Duckworth", "Kỹ năng sống", null, "tech", new DateTime(2026, 6, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Grit: Bền bỉ của Angela Duckworth là đầu sách tiêu biểu thuộc nhóm Kỹ năng sống, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, true, "9786042000239", 420, null, 2021, "NXB Lao động", new Guid("44444444-4444-4444-4444-444444444403"), "Grit: Bền bỉ" });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "Category", "CoverImageUrl", "CoverTheme", "CreatedAt", "Description", "IsArchived", "Isbn", "PageCount", "PreviewPdfUrl", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[,]
                {
                    { new Guid("22222222-2222-2222-2222-000000000255"), "Cal Newport", "Kỹ năng sống", null, "architecture", new DateTime(2026, 6, 12, 0, 0, 0, 0, DateTimeKind.Utc), "Làm việc sâu của Cal Newport là đầu sách tiêu biểu thuộc nhóm Kỹ năng sống, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000246", 380, null, 2022, "NXB Dân trí", new Guid("44444444-4444-4444-4444-444444444403"), "Làm việc sâu" },
                    { new Guid("22222222-2222-2222-2222-000000000256"), "Rolf Dobelli", "Kỹ năng sống", null, "economy", new DateTime(2026, 6, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Nghệ thuật tư duy rành mạch của Rolf Dobelli là đầu sách tiêu biểu thuộc nhóm Kỹ năng sống, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000253", 330, null, 2017, "NXB Thế giới", new Guid("44444444-4444-4444-4444-444444444403"), "Nghệ thuật tư duy rành mạch" },
                    { new Guid("22222222-2222-2222-2222-000000000257"), "Nhiều tác giả", "Kỹ năng sống", null, "science", new DateTime(2026, 6, 18, 0, 0, 0, 0, DateTimeKind.Utc), "Kỹ năng giao tiếp hiệu quả của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Kỹ năng sống, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000260", 240, null, 2019, "NXB Lao động", new Guid("44444444-4444-4444-4444-444444444403"), "Kỹ năng giao tiếp hiệu quả" },
                    { new Guid("22222222-2222-2222-2222-000000000258"), "Francesco Cirillo", "Kỹ năng sống", null, "tech", new DateTime(2026, 6, 21, 0, 0, 0, 0, DateTimeKind.Utc), "Quản lý thời gian theo phương pháp Pomodoro của Francesco Cirillo là đầu sách tiêu biểu thuộc nhóm Kỹ năng sống, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000277", 220, null, 2020, "NXB Lao động", new Guid("44444444-4444-4444-4444-444444444403"), "Quản lý thời gian theo phương pháp Pomodoro" },
                    { new Guid("22222222-2222-2222-2222-000000000259"), "Nhiều tác giả", "Kỹ năng sống", null, "architecture", new DateTime(2026, 6, 24, 0, 0, 0, 0, DateTimeKind.Utc), "Tài chính cá nhân cho người mới bắt đầu của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Kỹ năng sống, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000284", 280, null, 2022, "NXB Tài chính", new Guid("44444444-4444-4444-4444-444444444403"), "Tài chính cá nhân cho người mới bắt đầu" },
                    { new Guid("22222222-2222-2222-2222-000000000260"), "Carol Dweck", "Kỹ năng sống", null, "economy", new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Utc), "Mindset: Tư duy phát triển của Carol Dweck là đầu sách tiêu biểu thuộc nhóm Kỹ năng sống, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000291", 400, null, 2021, "NXB Dân trí", new Guid("44444444-4444-4444-4444-444444444403"), "Mindset: Tư duy phát triển" },
                    { new Guid("22222222-2222-2222-2222-000000000261"), "Nhiều tác giả", "Lịch sử", null, "science", new DateTime(2026, 6, 30, 0, 0, 0, 0, DateTimeKind.Utc), "Hồ Chí Minh: Tác phẩm và cuộc đời của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Lịch sử, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000307", 420, null, 2020, "NXB Chính trị Quốc gia", new Guid("44444444-4444-4444-4444-444444444404"), "Hồ Chí Minh: Tác phẩm và cuộc đời" },
                    { new Guid("22222222-2222-2222-2222-000000000262"), "Nhiều tác giả", "Lịch sử", null, "tech", new DateTime(2026, 7, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Lịch sử Việt Nam từ nguồn gốc đến thế kỷ XIX của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Lịch sử, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000314", 480, null, 2019, "NXB Giáo dục", new Guid("44444444-4444-4444-4444-444444444404"), "Lịch sử Việt Nam từ nguồn gốc đến thế kỷ XIX" },
                    { new Guid("22222222-2222-2222-2222-000000000263"), "Trần Trọng Kim", "Lịch sử", null, "architecture", new DateTime(2026, 7, 6, 0, 0, 0, 0, DateTimeKind.Utc), "Việt Nam sử lược của Trần Trọng Kim là đầu sách tiêu biểu thuộc nhóm Lịch sử, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000321", 520, null, 2018, "NXB Văn học", new Guid("44444444-4444-4444-4444-444444444404"), "Việt Nam sử lược" },
                    { new Guid("22222222-2222-2222-2222-000000000264"), "Ngô Sĩ Liên", "Lịch sử", null, "economy", new DateTime(2026, 7, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Đại Việt sử ký toàn thư (trích) của Ngô Sĩ Liên là đầu sách tiêu biểu thuộc nhóm Lịch sử, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000338", 600, null, 2017, "NXB Khoa học xã hội", new Guid("44444444-4444-4444-4444-444444444404"), "Đại Việt sử ký toàn thư (trích)" },
                    { new Guid("22222222-2222-2222-2222-000000000265"), "Nhiều tác giả", "Lịch sử", null, "science", new DateTime(2026, 7, 12, 0, 0, 0, 0, DateTimeKind.Utc), "Chiến thắng Điện Biên Phủ của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Lịch sử, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000345", 360, null, 2019, "NXB Chính trị Quốc gia", new Guid("44444444-4444-4444-4444-444444444404"), "Chiến thắng Điện Biên Phủ" }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "Category", "CoverImageUrl", "CoverTheme", "CreatedAt", "Description", "IsArchived", "IsFeatured", "Isbn", "PageCount", "PreviewPdfUrl", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[] { new Guid("22222222-2222-2222-2222-000000000266"), "Nhiều tác giả", "Lịch sử", null, "tech", new DateTime(2026, 7, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Tuyên ngôn độc lập và giá trị lịch sử của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Lịch sử, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, true, "9786042000352", 300, null, 2020, "NXB Chính trị Quốc gia", new Guid("44444444-4444-4444-4444-444444444404"), "Tuyên ngôn độc lập và giá trị lịch sử" });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "Category", "CoverImageUrl", "CoverTheme", "CreatedAt", "Description", "IsArchived", "Isbn", "PageCount", "PreviewPdfUrl", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[,]
                {
                    { new Guid("22222222-2222-2222-2222-000000000267"), "Nhiều tác giả", "Lịch sử", null, "architecture", new DateTime(2026, 7, 18, 0, 0, 0, 0, DateTimeKind.Utc), "Hành trình tìm đường cứu nước của Nguyễn Ái Quốc của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Lịch sử, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000369", 350, null, 2021, "NXB Chính trị Quốc gia", new Guid("44444444-4444-4444-4444-444444444404"), "Hành trình tìm đường cứu nước của Nguyễn Ái Quốc" },
                    { new Guid("22222222-2222-2222-2222-000000000268"), "Nhiều tác giả", "Lịch sử", null, "economy", new DateTime(2026, 7, 21, 0, 0, 0, 0, DateTimeKind.Utc), "Lịch sử thế giới cận đại của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Lịch sử, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000376", 410, null, 2018, "NXB Giáo dục", new Guid("44444444-4444-4444-4444-444444444404"), "Lịch sử thế giới cận đại" },
                    { new Guid("22222222-2222-2222-2222-000000000269"), "Nhiều tác giả", "Lịch sử", null, "science", new DateTime(2026, 7, 24, 0, 0, 0, 0, DateTimeKind.Utc), "Văn hóa và lịch sử Việt Nam của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Lịch sử, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000383", 390, null, 2019, "NXB Khoa học xã hội", new Guid("44444444-4444-4444-4444-444444444404"), "Văn hóa và lịch sử Việt Nam" },
                    { new Guid("22222222-2222-2222-2222-000000000270"), "Nhiều tác giả", "Lịch sử", null, "tech", new DateTime(2026, 7, 27, 0, 0, 0, 0, DateTimeKind.Utc), "Ký ức lịch sử và truyền thống cách mạng của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Lịch sử, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000390", 280, null, 2021, "NXB Chính trị Quốc gia", new Guid("44444444-4444-4444-4444-444444444404"), "Ký ức lịch sử và truyền thống cách mạng" },
                    { new Guid("22222222-2222-2222-2222-000000000271"), "Nhiều tác giả", "Công nghệ thông tin", null, "architecture", new DateTime(2026, 7, 30, 0, 0, 0, 0, DateTimeKind.Utc), "Cấu trúc dữ liệu và giải thuật của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Công nghệ thông tin, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000406", 480, null, 2020, "NXB Giáo dục", new Guid("44444444-4444-4444-4444-444444444405"), "Cấu trúc dữ liệu và giải thuật" },
                    { new Guid("22222222-2222-2222-2222-000000000272"), "Nhiều tác giả", "Công nghệ thông tin", null, "economy", new DateTime(2026, 8, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Lập trình Python cơ bản của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Công nghệ thông tin, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000413", 420, null, 2021, "NXB Bách Khoa", new Guid("44444444-4444-4444-4444-444444444405"), "Lập trình Python cơ bản" },
                    { new Guid("22222222-2222-2222-2222-000000000273"), "Nhiều tác giả", "Công nghệ thông tin", null, "science", new DateTime(2026, 8, 5, 0, 0, 0, 0, DateTimeKind.Utc), "Nhập môn trí tuệ nhân tạo của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Công nghệ thông tin, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000420", 520, null, 2022, "NXB Bách Khoa", new Guid("44444444-4444-4444-4444-444444444405"), "Nhập môn trí tuệ nhân tạo" },
                    { new Guid("22222222-2222-2222-2222-000000000274"), "Nhiều tác giả", "Công nghệ thông tin", null, "tech", new DateTime(2026, 8, 8, 0, 0, 0, 0, DateTimeKind.Utc), "Mạng máy tính và Internet của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Công nghệ thông tin, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000437", 400, null, 2019, "NXB Giáo dục", new Guid("44444444-4444-4444-4444-444444444405"), "Mạng máy tính và Internet" },
                    { new Guid("22222222-2222-2222-2222-000000000275"), "Nhiều tác giả", "Công nghệ thông tin", null, "architecture", new DateTime(2026, 8, 11, 0, 0, 0, 0, DateTimeKind.Utc), "Cơ sở dữ liệu quan hệ của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Công nghệ thông tin, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000444", 450, null, 2020, "NXB Bách Khoa", new Guid("44444444-4444-4444-4444-444444444405"), "Cơ sở dữ liệu quan hệ" },
                    { new Guid("22222222-2222-2222-2222-000000000276"), "Nhiều tác giả", "Công nghệ thông tin", null, "economy", new DateTime(2026, 8, 14, 0, 0, 0, 0, DateTimeKind.Utc), "An toàn thông tin cho người dùng của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Công nghệ thông tin, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000451", 360, null, 2021, "NXB Thông tin và Truyền thông", new Guid("44444444-4444-4444-4444-444444444405"), "An toàn thông tin cho người dùng" },
                    { new Guid("22222222-2222-2222-2222-000000000277"), "Nhiều tác giả", "Công nghệ thông tin", null, "science", new DateTime(2026, 8, 17, 0, 0, 0, 0, DateTimeKind.Utc), "Thiết kế web hiện đại của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Công nghệ thông tin, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000468", 380, null, 2022, "NXB Bách Khoa", new Guid("44444444-4444-4444-4444-444444444405"), "Thiết kế web hiện đại" },
                    { new Guid("22222222-2222-2222-2222-000000000278"), "Nhiều tác giả", "Công nghệ thông tin", null, "tech", new DateTime(2026, 8, 20, 0, 0, 0, 0, DateTimeKind.Utc), "Học máy ứng dụng của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Công nghệ thông tin, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000475", 500, null, 2022, "NXB Bách Khoa", new Guid("44444444-4444-4444-4444-444444444405"), "Học máy ứng dụng" }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "Category", "CoverImageUrl", "CoverTheme", "CreatedAt", "Description", "IsArchived", "IsFeatured", "Isbn", "PageCount", "PreviewPdfUrl", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[] { new Guid("22222222-2222-2222-2222-000000000279"), "Nhiều tác giả", "Công nghệ thông tin", null, "architecture", new DateTime(2026, 8, 23, 0, 0, 0, 0, DateTimeKind.Utc), "Điện tử cơ bản cho học sinh của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Công nghệ thông tin, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, true, "9786042000482", 300, null, 2018, "NXB Giáo dục", new Guid("44444444-4444-4444-4444-444444444405"), "Điện tử cơ bản cho học sinh" });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "Category", "CoverImageUrl", "CoverTheme", "CreatedAt", "Description", "IsArchived", "Isbn", "PageCount", "PreviewPdfUrl", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[,]
                {
                    { new Guid("22222222-2222-2222-2222-000000000280"), "Nhiều tác giả", "Công nghệ thông tin", null, "economy", new DateTime(2026, 8, 26, 0, 0, 0, 0, DateTimeKind.Utc), "Sáng tạo với Arduino và robot của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Công nghệ thông tin, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000499", 340, null, 2021, "NXB Trẻ", new Guid("44444444-4444-4444-4444-444444444405"), "Sáng tạo với Arduino và robot" },
                    { new Guid("22222222-2222-2222-2222-000000000281"), "Ernst Gombrich", "Nghệ thuật", null, "science", new DateTime(2026, 8, 29, 0, 0, 0, 0, DateTimeKind.Utc), "Lịch sử nghệ thuật của Ernst Gombrich là đầu sách tiêu biểu thuộc nhóm Nghệ thuật, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000505", 680, null, 2019, "NXB Tri thức", new Guid("44444444-4444-4444-4444-444444444406"), "Lịch sử nghệ thuật" },
                    { new Guid("22222222-2222-2222-2222-000000000282"), "Nhiều tác giả", "Nghệ thuật", null, "tech", new DateTime(2026, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Những nguyên lý thiết kế của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Nghệ thuật, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000512", 320, null, 2020, "NXB Xây dựng", new Guid("44444444-4444-4444-4444-444444444406"), "Những nguyên lý thiết kế" },
                    { new Guid("22222222-2222-2222-2222-000000000283"), "Nhiều tác giả", "Nghệ thuật", null, "architecture", new DateTime(2026, 9, 4, 0, 0, 0, 0, DateTimeKind.Utc), "Màu sắc và bố cục của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Nghệ thuật, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000529", 280, null, 2018, "NXB Mỹ thuật", new Guid("44444444-4444-4444-4444-444444444406"), "Màu sắc và bố cục" },
                    { new Guid("22222222-2222-2222-2222-000000000284"), "Nhiều tác giả", "Nghệ thuật", null, "economy", new DateTime(2026, 9, 7, 0, 0, 0, 0, DateTimeKind.Utc), "Âm nhạc cổ điển nhập môn của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Nghệ thuật, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000536", 340, null, 2019, "NXB Âm nhạc", new Guid("44444444-4444-4444-4444-444444444406"), "Âm nhạc cổ điển nhập môn" },
                    { new Guid("22222222-2222-2222-2222-000000000285"), "Nhiều tác giả", "Nghệ thuật", null, "science", new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Utc), "Nhiếp ảnh: Ngôn ngữ ánh sáng của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Nghệ thuật, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000543", 300, null, 2021, "NXB Văn hóa", new Guid("44444444-4444-4444-4444-444444444406"), "Nhiếp ảnh: Ngôn ngữ ánh sáng" },
                    { new Guid("22222222-2222-2222-2222-000000000286"), "Nhiều tác giả", "Nghệ thuật", null, "tech", new DateTime(2026, 9, 13, 0, 0, 0, 0, DateTimeKind.Utc), "Kiến trúc Việt Nam truyền thống của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Nghệ thuật, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000550", 360, null, 2020, "NXB Xây dựng", new Guid("44444444-4444-4444-4444-444444444406"), "Kiến trúc Việt Nam truyền thống" },
                    { new Guid("22222222-2222-2222-2222-000000000287"), "Nhiều tác giả", "Nghệ thuật", null, "architecture", new DateTime(2026, 9, 16, 0, 0, 0, 0, DateTimeKind.Utc), "Hội họa Ấn tượng của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Nghệ thuật, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000567", 310, null, 2017, "NXB Mỹ thuật", new Guid("44444444-4444-4444-4444-444444444406"), "Hội họa Ấn tượng" },
                    { new Guid("22222222-2222-2222-2222-000000000288"), "Nhiều tác giả", "Nghệ thuật", null, "economy", new DateTime(2026, 9, 19, 0, 0, 0, 0, DateTimeKind.Utc), "Thiết kế đồ họa thực hành của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Nghệ thuật, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000574", 330, null, 2022, "NXB Văn hóa", new Guid("44444444-4444-4444-4444-444444444406"), "Thiết kế đồ họa thực hành" },
                    { new Guid("22222222-2222-2222-2222-000000000289"), "Nhiều tác giả", "Nghệ thuật", null, "science", new DateTime(2026, 9, 22, 0, 0, 0, 0, DateTimeKind.Utc), "Điện ảnh: Nghệ thuật kể chuyện của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Nghệ thuật, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000581", 400, null, 2021, "NXB Thế giới", new Guid("44444444-4444-4444-4444-444444444406"), "Điện ảnh: Nghệ thuật kể chuyện" },
                    { new Guid("22222222-2222-2222-2222-000000000290"), "Nhiều tác giả", "Nghệ thuật", null, "tech", new DateTime(2026, 9, 25, 0, 0, 0, 0, DateTimeKind.Utc), "Mỹ thuật ứng dụng đương đại của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Nghệ thuật, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000598", 290, null, 2022, "NXB Mỹ thuật", new Guid("44444444-4444-4444-4444-444444444406"), "Mỹ thuật ứng dụng đương đại" }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "Category", "CoverImageUrl", "CoverTheme", "CreatedAt", "Description", "IsArchived", "IsFeatured", "Isbn", "PageCount", "PreviewPdfUrl", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[] { new Guid("22222222-2222-2222-2222-000000000291"), "Nhiều tác giả", "Danh nhân", null, "architecture", new DateTime(2026, 9, 28, 0, 0, 0, 0, DateTimeKind.Utc), "Bill Gates: Cuộc đời và sự nghiệp của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Danh nhân, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, true, "9786042000604", 480, null, 2020, "NXB Thế giới", new Guid("44444444-4444-4444-4444-444444444407"), "Bill Gates: Cuộc đời và sự nghiệp" });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "Category", "CoverImageUrl", "CoverTheme", "CreatedAt", "Description", "IsArchived", "Isbn", "PageCount", "PreviewPdfUrl", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[,]
                {
                    { new Guid("22222222-2222-2222-2222-000000000292"), "Nhiều tác giả", "Danh nhân", null, "economy", new DateTime(2026, 10, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Warren Buffett: Đầu tư và triết lý sống của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Danh nhân, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000611", 420, null, 2019, "NXB Tài chính", new Guid("44444444-4444-4444-4444-444444444407"), "Warren Buffett: Đầu tư và triết lý sống" },
                    { new Guid("22222222-2222-2222-2222-000000000293"), "Nhiều tác giả", "Danh nhân", null, "science", new DateTime(2026, 10, 4, 0, 0, 0, 0, DateTimeKind.Utc), "Nelson Mandela: Cuộc đời vĩ đại của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Danh nhân, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000628", 520, null, 2018, "NXB Thế giới", new Guid("44444444-4444-4444-4444-444444444407"), "Nelson Mandela: Cuộc đời vĩ đại" },
                    { new Guid("22222222-2222-2222-2222-000000000294"), "Nhiều tác giả", "Danh nhân", null, "tech", new DateTime(2026, 10, 7, 0, 0, 0, 0, DateTimeKind.Utc), "Marie Curie và khoa học hiện đại của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Danh nhân, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000635", 360, null, 2019, "NXB Khoa học", new Guid("44444444-4444-4444-4444-444444444407"), "Marie Curie và khoa học hiện đại" },
                    { new Guid("22222222-2222-2222-2222-000000000295"), "Nhiều tác giả", "Danh nhân", null, "architecture", new DateTime(2026, 10, 10, 0, 0, 0, 0, DateTimeKind.Utc), "Ada Lovelace: Người tiên phong máy tính của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Danh nhân, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000642", 300, null, 2021, "NXB Bách Khoa", new Guid("44444444-4444-4444-4444-444444444407"), "Ada Lovelace: Người tiên phong máy tính" },
                    { new Guid("22222222-2222-2222-2222-000000000296"), "Nhiều tác giả", "Danh nhân", null, "economy", new DateTime(2026, 10, 13, 0, 0, 0, 0, DateTimeKind.Utc), "Alan Turing: Trí tuệ và bí ẩn của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Danh nhân, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000659", 380, null, 2020, "NXB Thế giới", new Guid("44444444-4444-4444-4444-444444444407"), "Alan Turing: Trí tuệ và bí ẩn" },
                    { new Guid("22222222-2222-2222-2222-000000000297"), "Nhiều tác giả", "Danh nhân", null, "science", new DateTime(2026, 10, 16, 0, 0, 0, 0, DateTimeKind.Utc), "Stephen Hawking: Vũ trụ và cuộc đời của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Danh nhân, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000666", 350, null, 2021, "NXB Trẻ", new Guid("44444444-4444-4444-4444-444444444407"), "Stephen Hawking: Vũ trụ và cuộc đời" },
                    { new Guid("22222222-2222-2222-2222-000000000298"), "Nhiều tác giả", "Danh nhân", null, "tech", new DateTime(2026, 10, 19, 0, 0, 0, 0, DateTimeKind.Utc), "Những danh nhân Việt Nam tiêu biểu của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Danh nhân, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000673", 320, null, 2020, "NXB Giáo dục", new Guid("44444444-4444-4444-4444-444444444407"), "Những danh nhân Việt Nam tiêu biểu" },
                    { new Guid("22222222-2222-2222-2222-000000000299"), "Nhiều tác giả", "Danh nhân", null, "architecture", new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Utc), "Katherine Johnson: Người tính toán của NASA của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Danh nhân, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000680", 280, null, 2022, "NXB Thế giới", new Guid("44444444-4444-4444-4444-444444444407"), "Katherine Johnson: Người tính toán của NASA" },
                    { new Guid("22222222-2222-2222-2222-000000000300"), "Nhiều tác giả", "Danh nhân", null, "economy", new DateTime(2026, 10, 25, 0, 0, 0, 0, DateTimeKind.Utc), "Nikola Tesla: Thiên tài điện học của Nhiều tác giả là đầu sách tiêu biểu thuộc nhóm Danh nhân, phù hợp cho bạn đọc tham khảo và nghiên cứu.", false, "9786042000697", 360, null, 2019, "NXB Khoa học", new Guid("44444444-4444-4444-4444-444444444407"), "Nikola Tesla: Thiên tài điện học" }
                });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555501"),
                columns: new[] { "Address", "Name" },
                values: new object[] { "Số 1 Đại Cồ Việt, Hà Nội", "Chi nhánh Trung tâm" });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444401"),
                columns: new[] { "AreaCode", "Description", "Name" },
                values: new object[] { "Khu A – Kệ VH01", "Tác phẩm văn học, truyện ngắn, thơ ca Việt Nam.", "Văn học Việt Nam" });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444402"),
                columns: new[] { "AreaCode", "Description", "Name" },
                values: new object[] { "Khu B – Kệ KH02", "Toán, lý, hóa, sinh và sách tham khảo khoa học.", "Khoa học tự nhiên" });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444403"),
                columns: new[] { "AreaCode", "Description", "Name" },
                values: new object[] { "Khu A – Kệ KN03", "Phát triển bản thân, giao tiếp, tài chính cá nhân.", "Kỹ năng sống" });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444404"),
                columns: new[] { "AreaCode", "Description", "Name" },
                values: new object[] { "Khu C – Kệ BH04", "Sách về Chủ tịch Hồ Chí Minh, lịch sử và truyền thống cách mạng.", "Tủ sách Bác Hồ" });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444405"),
                columns: new[] { "AreaCode", "Description", "Name" },
                values: new object[] { "Khu B – Kệ ST05", "Công nghệ, kỹ thuật, tin học và các dự án sáng tạo.", "STEM & Sáng tạo" });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444406"),
                columns: new[] { "AreaCode", "Description", "Name" },
                values: new object[] { "Khu C – Kệ NT06", "Hội họa, âm nhạc, thiết kế và mỹ thuật ứng dụng.", "Nghệ thuật" });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444407"),
                columns: new[] { "AreaCode", "Description", "Name" },
                values: new object[] { "Khu A – Kệ DN07", "Tiểu sử, câu chuyện về các danh nhân và nhà khoa học.", "Danh nhân thế giới" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111101"),
                column: "Name",
                value: "Nguyễn Văn An");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111102"),
                column: "Name",
                value: "Trần Thị Bình");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111103"),
                column: "Name",
                value: "Lê Văn Cường");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111104"),
                column: "Name",
                value: "Quản trị viên");

            migrationBuilder.InsertData(
                table: "BookCopies",
                columns: new[] { "Id", "BookId", "BranchId", "IsArchived", "Status" },
                values: new object[,]
                {
                    { new Guid("33333333-3333-3333-3333-003100000001"), new Guid("22222222-2222-2222-2222-000000000231"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-003100000002"), new Guid("22222222-2222-2222-2222-000000000231"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Borrowed" },
                    { new Guid("33333333-3333-3333-3333-003100000003"), new Guid("22222222-2222-2222-2222-000000000231"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-003200000001"), new Guid("22222222-2222-2222-2222-000000000232"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-003200000002"), new Guid("22222222-2222-2222-2222-000000000232"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-003200000003"), new Guid("22222222-2222-2222-2222-000000000232"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-003300000001"), new Guid("22222222-2222-2222-2222-000000000233"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-003300000002"), new Guid("22222222-2222-2222-2222-000000000233"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-003300000003"), new Guid("22222222-2222-2222-2222-000000000233"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-003400000001"), new Guid("22222222-2222-2222-2222-000000000234"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-003400000002"), new Guid("22222222-2222-2222-2222-000000000234"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-003400000003"), new Guid("22222222-2222-2222-2222-000000000234"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-003500000001"), new Guid("22222222-2222-2222-2222-000000000235"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-003500000002"), new Guid("22222222-2222-2222-2222-000000000235"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-003500000003"), new Guid("22222222-2222-2222-2222-000000000235"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-003600000001"), new Guid("22222222-2222-2222-2222-000000000236"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-003600000002"), new Guid("22222222-2222-2222-2222-000000000236"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Borrowed" },
                    { new Guid("33333333-3333-3333-3333-003600000003"), new Guid("22222222-2222-2222-2222-000000000236"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Reserved" },
                    { new Guid("33333333-3333-3333-3333-003700000001"), new Guid("22222222-2222-2222-2222-000000000237"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-003700000002"), new Guid("22222222-2222-2222-2222-000000000237"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-003700000003"), new Guid("22222222-2222-2222-2222-000000000237"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-003800000001"), new Guid("22222222-2222-2222-2222-000000000238"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-003800000002"), new Guid("22222222-2222-2222-2222-000000000238"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-003800000003"), new Guid("22222222-2222-2222-2222-000000000238"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-003900000001"), new Guid("22222222-2222-2222-2222-000000000239"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-003900000002"), new Guid("22222222-2222-2222-2222-000000000239"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-003900000003"), new Guid("22222222-2222-2222-2222-000000000239"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-004000000001"), new Guid("22222222-2222-2222-2222-000000000240"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-004000000002"), new Guid("22222222-2222-2222-2222-000000000240"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-004000000003"), new Guid("22222222-2222-2222-2222-000000000240"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-004100000001"), new Guid("22222222-2222-2222-2222-000000000241"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-004100000002"), new Guid("22222222-2222-2222-2222-000000000241"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Borrowed" },
                    { new Guid("33333333-3333-3333-3333-004100000003"), new Guid("22222222-2222-2222-2222-000000000241"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-004200000001"), new Guid("22222222-2222-2222-2222-000000000242"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-004200000002"), new Guid("22222222-2222-2222-2222-000000000242"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-004200000003"), new Guid("22222222-2222-2222-2222-000000000242"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-004300000001"), new Guid("22222222-2222-2222-2222-000000000243"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-004300000002"), new Guid("22222222-2222-2222-2222-000000000243"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-004300000003"), new Guid("22222222-2222-2222-2222-000000000243"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Reserved" },
                    { new Guid("33333333-3333-3333-3333-004400000001"), new Guid("22222222-2222-2222-2222-000000000244"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-004400000002"), new Guid("22222222-2222-2222-2222-000000000244"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-004400000003"), new Guid("22222222-2222-2222-2222-000000000244"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-004500000001"), new Guid("22222222-2222-2222-2222-000000000245"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-004500000002"), new Guid("22222222-2222-2222-2222-000000000245"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-004500000003"), new Guid("22222222-2222-2222-2222-000000000245"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-004600000001"), new Guid("22222222-2222-2222-2222-000000000246"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-004600000002"), new Guid("22222222-2222-2222-2222-000000000246"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Borrowed" },
                    { new Guid("33333333-3333-3333-3333-004600000003"), new Guid("22222222-2222-2222-2222-000000000246"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-004700000001"), new Guid("22222222-2222-2222-2222-000000000247"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-004700000002"), new Guid("22222222-2222-2222-2222-000000000247"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-004700000003"), new Guid("22222222-2222-2222-2222-000000000247"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-004800000001"), new Guid("22222222-2222-2222-2222-000000000248"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-004800000002"), new Guid("22222222-2222-2222-2222-000000000248"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-004800000003"), new Guid("22222222-2222-2222-2222-000000000248"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-004900000001"), new Guid("22222222-2222-2222-2222-000000000249"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-004900000002"), new Guid("22222222-2222-2222-2222-000000000249"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-004900000003"), new Guid("22222222-2222-2222-2222-000000000249"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-005000000001"), new Guid("22222222-2222-2222-2222-000000000250"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-005000000002"), new Guid("22222222-2222-2222-2222-000000000250"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-005000000003"), new Guid("22222222-2222-2222-2222-000000000250"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Reserved" },
                    { new Guid("33333333-3333-3333-3333-005100000001"), new Guid("22222222-2222-2222-2222-000000000251"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-005100000002"), new Guid("22222222-2222-2222-2222-000000000251"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Borrowed" },
                    { new Guid("33333333-3333-3333-3333-005100000003"), new Guid("22222222-2222-2222-2222-000000000251"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-005200000001"), new Guid("22222222-2222-2222-2222-000000000252"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-005200000002"), new Guid("22222222-2222-2222-2222-000000000252"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-005200000003"), new Guid("22222222-2222-2222-2222-000000000252"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-005300000001"), new Guid("22222222-2222-2222-2222-000000000253"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-005300000002"), new Guid("22222222-2222-2222-2222-000000000253"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-005300000003"), new Guid("22222222-2222-2222-2222-000000000253"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-005400000001"), new Guid("22222222-2222-2222-2222-000000000254"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-005400000002"), new Guid("22222222-2222-2222-2222-000000000254"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-005400000003"), new Guid("22222222-2222-2222-2222-000000000254"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-005500000001"), new Guid("22222222-2222-2222-2222-000000000255"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-005500000002"), new Guid("22222222-2222-2222-2222-000000000255"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-005500000003"), new Guid("22222222-2222-2222-2222-000000000255"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-005600000001"), new Guid("22222222-2222-2222-2222-000000000256"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-005600000002"), new Guid("22222222-2222-2222-2222-000000000256"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Borrowed" },
                    { new Guid("33333333-3333-3333-3333-005600000003"), new Guid("22222222-2222-2222-2222-000000000256"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-005700000001"), new Guid("22222222-2222-2222-2222-000000000257"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-005700000002"), new Guid("22222222-2222-2222-2222-000000000257"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-005700000003"), new Guid("22222222-2222-2222-2222-000000000257"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Reserved" },
                    { new Guid("33333333-3333-3333-3333-005800000001"), new Guid("22222222-2222-2222-2222-000000000258"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-005800000002"), new Guid("22222222-2222-2222-2222-000000000258"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-005800000003"), new Guid("22222222-2222-2222-2222-000000000258"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-005900000001"), new Guid("22222222-2222-2222-2222-000000000259"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-005900000002"), new Guid("22222222-2222-2222-2222-000000000259"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-005900000003"), new Guid("22222222-2222-2222-2222-000000000259"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-006000000001"), new Guid("22222222-2222-2222-2222-000000000260"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-006000000002"), new Guid("22222222-2222-2222-2222-000000000260"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-006000000003"), new Guid("22222222-2222-2222-2222-000000000260"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-006100000001"), new Guid("22222222-2222-2222-2222-000000000261"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-006100000002"), new Guid("22222222-2222-2222-2222-000000000261"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Borrowed" },
                    { new Guid("33333333-3333-3333-3333-006100000003"), new Guid("22222222-2222-2222-2222-000000000261"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-006200000001"), new Guid("22222222-2222-2222-2222-000000000262"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-006200000002"), new Guid("22222222-2222-2222-2222-000000000262"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-006200000003"), new Guid("22222222-2222-2222-2222-000000000262"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-006300000001"), new Guid("22222222-2222-2222-2222-000000000263"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-006300000002"), new Guid("22222222-2222-2222-2222-000000000263"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-006300000003"), new Guid("22222222-2222-2222-2222-000000000263"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-006400000001"), new Guid("22222222-2222-2222-2222-000000000264"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-006400000002"), new Guid("22222222-2222-2222-2222-000000000264"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-006400000003"), new Guid("22222222-2222-2222-2222-000000000264"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Reserved" },
                    { new Guid("33333333-3333-3333-3333-006500000001"), new Guid("22222222-2222-2222-2222-000000000265"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-006500000002"), new Guid("22222222-2222-2222-2222-000000000265"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-006500000003"), new Guid("22222222-2222-2222-2222-000000000265"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-006600000001"), new Guid("22222222-2222-2222-2222-000000000266"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-006600000002"), new Guid("22222222-2222-2222-2222-000000000266"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Borrowed" },
                    { new Guid("33333333-3333-3333-3333-006600000003"), new Guid("22222222-2222-2222-2222-000000000266"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-006700000001"), new Guid("22222222-2222-2222-2222-000000000267"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-006700000002"), new Guid("22222222-2222-2222-2222-000000000267"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-006700000003"), new Guid("22222222-2222-2222-2222-000000000267"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-006800000001"), new Guid("22222222-2222-2222-2222-000000000268"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-006800000002"), new Guid("22222222-2222-2222-2222-000000000268"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-006800000003"), new Guid("22222222-2222-2222-2222-000000000268"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-006900000001"), new Guid("22222222-2222-2222-2222-000000000269"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-006900000002"), new Guid("22222222-2222-2222-2222-000000000269"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-006900000003"), new Guid("22222222-2222-2222-2222-000000000269"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-007000000001"), new Guid("22222222-2222-2222-2222-000000000270"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-007000000002"), new Guid("22222222-2222-2222-2222-000000000270"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-007000000003"), new Guid("22222222-2222-2222-2222-000000000270"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-007100000001"), new Guid("22222222-2222-2222-2222-000000000271"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-007100000002"), new Guid("22222222-2222-2222-2222-000000000271"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Borrowed" },
                    { new Guid("33333333-3333-3333-3333-007100000003"), new Guid("22222222-2222-2222-2222-000000000271"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Reserved" },
                    { new Guid("33333333-3333-3333-3333-007200000001"), new Guid("22222222-2222-2222-2222-000000000272"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-007200000002"), new Guid("22222222-2222-2222-2222-000000000272"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-007200000003"), new Guid("22222222-2222-2222-2222-000000000272"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-007300000001"), new Guid("22222222-2222-2222-2222-000000000273"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-007300000002"), new Guid("22222222-2222-2222-2222-000000000273"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-007300000003"), new Guid("22222222-2222-2222-2222-000000000273"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-007400000001"), new Guid("22222222-2222-2222-2222-000000000274"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-007400000002"), new Guid("22222222-2222-2222-2222-000000000274"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-007400000003"), new Guid("22222222-2222-2222-2222-000000000274"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-007500000001"), new Guid("22222222-2222-2222-2222-000000000275"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-007500000002"), new Guid("22222222-2222-2222-2222-000000000275"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-007500000003"), new Guid("22222222-2222-2222-2222-000000000275"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-007600000001"), new Guid("22222222-2222-2222-2222-000000000276"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-007600000002"), new Guid("22222222-2222-2222-2222-000000000276"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Borrowed" },
                    { new Guid("33333333-3333-3333-3333-007600000003"), new Guid("22222222-2222-2222-2222-000000000276"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-007700000001"), new Guid("22222222-2222-2222-2222-000000000277"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-007700000002"), new Guid("22222222-2222-2222-2222-000000000277"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-007700000003"), new Guid("22222222-2222-2222-2222-000000000277"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-007800000001"), new Guid("22222222-2222-2222-2222-000000000278"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-007800000002"), new Guid("22222222-2222-2222-2222-000000000278"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-007800000003"), new Guid("22222222-2222-2222-2222-000000000278"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Reserved" },
                    { new Guid("33333333-3333-3333-3333-007900000001"), new Guid("22222222-2222-2222-2222-000000000279"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-007900000002"), new Guid("22222222-2222-2222-2222-000000000279"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-007900000003"), new Guid("22222222-2222-2222-2222-000000000279"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-008000000001"), new Guid("22222222-2222-2222-2222-000000000280"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-008000000002"), new Guid("22222222-2222-2222-2222-000000000280"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-008000000003"), new Guid("22222222-2222-2222-2222-000000000280"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-008100000001"), new Guid("22222222-2222-2222-2222-000000000281"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-008100000002"), new Guid("22222222-2222-2222-2222-000000000281"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Borrowed" },
                    { new Guid("33333333-3333-3333-3333-008100000003"), new Guid("22222222-2222-2222-2222-000000000281"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-008200000001"), new Guid("22222222-2222-2222-2222-000000000282"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-008200000002"), new Guid("22222222-2222-2222-2222-000000000282"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-008200000003"), new Guid("22222222-2222-2222-2222-000000000282"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-008300000001"), new Guid("22222222-2222-2222-2222-000000000283"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-008300000002"), new Guid("22222222-2222-2222-2222-000000000283"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-008300000003"), new Guid("22222222-2222-2222-2222-000000000283"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-008400000001"), new Guid("22222222-2222-2222-2222-000000000284"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-008400000002"), new Guid("22222222-2222-2222-2222-000000000284"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-008400000003"), new Guid("22222222-2222-2222-2222-000000000284"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-008500000001"), new Guid("22222222-2222-2222-2222-000000000285"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-008500000002"), new Guid("22222222-2222-2222-2222-000000000285"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-008500000003"), new Guid("22222222-2222-2222-2222-000000000285"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Reserved" },
                    { new Guid("33333333-3333-3333-3333-008600000001"), new Guid("22222222-2222-2222-2222-000000000286"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-008600000002"), new Guid("22222222-2222-2222-2222-000000000286"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Borrowed" },
                    { new Guid("33333333-3333-3333-3333-008600000003"), new Guid("22222222-2222-2222-2222-000000000286"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-008700000001"), new Guid("22222222-2222-2222-2222-000000000287"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-008700000002"), new Guid("22222222-2222-2222-2222-000000000287"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-008700000003"), new Guid("22222222-2222-2222-2222-000000000287"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-008800000001"), new Guid("22222222-2222-2222-2222-000000000288"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-008800000002"), new Guid("22222222-2222-2222-2222-000000000288"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-008800000003"), new Guid("22222222-2222-2222-2222-000000000288"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-008900000001"), new Guid("22222222-2222-2222-2222-000000000289"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-008900000002"), new Guid("22222222-2222-2222-2222-000000000289"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-008900000003"), new Guid("22222222-2222-2222-2222-000000000289"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-009000000001"), new Guid("22222222-2222-2222-2222-000000000290"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-009000000002"), new Guid("22222222-2222-2222-2222-000000000290"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-009000000003"), new Guid("22222222-2222-2222-2222-000000000290"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-009100000001"), new Guid("22222222-2222-2222-2222-000000000291"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-009100000002"), new Guid("22222222-2222-2222-2222-000000000291"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Borrowed" },
                    { new Guid("33333333-3333-3333-3333-009100000003"), new Guid("22222222-2222-2222-2222-000000000291"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-009200000001"), new Guid("22222222-2222-2222-2222-000000000292"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-009200000002"), new Guid("22222222-2222-2222-2222-000000000292"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-009200000003"), new Guid("22222222-2222-2222-2222-000000000292"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Reserved" },
                    { new Guid("33333333-3333-3333-3333-009300000001"), new Guid("22222222-2222-2222-2222-000000000293"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-009300000002"), new Guid("22222222-2222-2222-2222-000000000293"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-009300000003"), new Guid("22222222-2222-2222-2222-000000000293"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-009400000001"), new Guid("22222222-2222-2222-2222-000000000294"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-009400000002"), new Guid("22222222-2222-2222-2222-000000000294"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-009400000003"), new Guid("22222222-2222-2222-2222-000000000294"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-009500000001"), new Guid("22222222-2222-2222-2222-000000000295"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-009500000002"), new Guid("22222222-2222-2222-2222-000000000295"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-009500000003"), new Guid("22222222-2222-2222-2222-000000000295"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-009600000001"), new Guid("22222222-2222-2222-2222-000000000296"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-009600000002"), new Guid("22222222-2222-2222-2222-000000000296"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Borrowed" },
                    { new Guid("33333333-3333-3333-3333-009600000003"), new Guid("22222222-2222-2222-2222-000000000296"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-009700000001"), new Guid("22222222-2222-2222-2222-000000000297"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-009700000002"), new Guid("22222222-2222-2222-2222-000000000297"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-009700000003"), new Guid("22222222-2222-2222-2222-000000000297"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-009800000001"), new Guid("22222222-2222-2222-2222-000000000298"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-009800000002"), new Guid("22222222-2222-2222-2222-000000000298"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-009800000003"), new Guid("22222222-2222-2222-2222-000000000298"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-009900000001"), new Guid("22222222-2222-2222-2222-000000000299"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-009900000002"), new Guid("22222222-2222-2222-2222-000000000299"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-009900000003"), new Guid("22222222-2222-2222-2222-000000000299"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Reserved" },
                    { new Guid("33333333-3333-3333-3333-010000000001"), new Guid("22222222-2222-2222-2222-000000000300"), new Guid("55555555-5555-5555-5555-555555555501"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-010000000002"), new Guid("22222222-2222-2222-2222-000000000300"), new Guid("55555555-5555-5555-5555-555555555502"), false, "Available" },
                    { new Guid("33333333-3333-3333-3333-010000000003"), new Guid("22222222-2222-2222-2222-000000000300"), new Guid("55555555-5555-5555-5555-555555555503"), false, "Available" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003100000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003100000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003100000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003200000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003200000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003200000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003300000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003300000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003300000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003400000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003400000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003400000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003500000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003500000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003500000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003600000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003600000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003600000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003700000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003700000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003700000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003800000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003800000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003800000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003900000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003900000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003900000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004000000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004000000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004000000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004100000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004100000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004100000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004200000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004200000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004200000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004300000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004300000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004300000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004400000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004400000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004400000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004500000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004500000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004500000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004600000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004600000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004600000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004700000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004700000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004700000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004800000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004800000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004800000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004900000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004900000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-004900000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005000000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005000000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005000000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005100000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005100000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005100000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005200000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005200000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005200000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005300000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005300000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005300000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005400000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005400000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005400000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005500000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005500000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005500000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005600000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005600000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005600000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005700000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005700000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005700000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005800000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005800000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005800000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005900000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005900000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-005900000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006000000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006000000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006000000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006100000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006100000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006100000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006200000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006200000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006200000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006300000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006300000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006300000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006400000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006400000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006400000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006500000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006500000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006500000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006600000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006600000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006600000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006700000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006700000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006700000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006800000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006800000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006800000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006900000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006900000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-006900000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007000000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007000000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007000000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007100000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007100000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007100000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007200000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007200000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007200000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007300000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007300000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007300000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007400000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007400000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007400000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007500000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007500000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007500000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007600000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007600000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007600000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007700000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007700000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007700000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007800000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007800000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007800000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007900000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007900000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-007900000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008000000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008000000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008000000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008100000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008100000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008100000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008200000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008200000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008200000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008300000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008300000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008300000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008400000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008400000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008400000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008500000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008500000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008500000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008600000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008600000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008600000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008700000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008700000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008700000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008800000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008800000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008800000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008900000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008900000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-008900000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009000000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009000000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009000000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009100000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009100000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009100000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009200000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009200000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009200000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009300000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009300000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009300000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009400000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009400000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009400000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009500000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009500000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009500000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009600000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009600000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009600000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009700000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009700000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009700000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009800000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009800000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009800000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009900000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009900000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-009900000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-010000000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-010000000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-010000000003"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000231"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000232"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000233"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000234"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000235"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000236"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000237"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000238"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000239"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000240"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000241"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000242"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000243"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000244"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000245"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000246"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000247"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000248"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000249"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000250"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000251"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000252"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000253"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000254"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000255"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000256"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000257"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000258"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000259"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000260"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000261"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000262"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000263"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000264"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000265"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000266"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000267"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000268"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000269"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000270"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000271"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000272"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000273"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000274"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000275"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000276"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000277"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000278"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000279"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000280"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000281"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000282"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000283"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000284"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000285"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000286"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000287"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000288"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000289"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000290"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000291"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000292"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000293"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000294"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000295"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000296"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000297"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000298"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000299"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-000000000300"));

migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000100000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000100000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000200000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000200000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000300000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000300000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000400000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000400000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000500000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000500000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000600000002"),
                columns: new[] { "BranchId", "Status" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), "Available" });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000600000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000700000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000700000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000800000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000800000003"),
                columns: new[] { "BranchId", "Status" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), "Available" });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000900000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000900000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001000000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001000000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001100000002"),
                columns: new[] { "BranchId", "Status" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), "Available" });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001100000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001200000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001200000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001300000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001300000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001400000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001400000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001500000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001500000003"),
                columns: new[] { "BranchId", "Status" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), "Available" });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001600000002"),
                columns: new[] { "BranchId", "Status" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), "Available" });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001600000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001700000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001700000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001800000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001800000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001900000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001900000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002000000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002000000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002100000002"),
                columns: new[] { "BranchId", "Status" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), "Available" });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002100000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002200000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002200000003"),
                columns: new[] { "BranchId", "Status" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), "Available" });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002300000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002300000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002400000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002400000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002500000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002500000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002600000002"),
                columns: new[] { "BranchId", "Status" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), "Available" });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002600000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002700000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002700000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002800000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002800000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002900000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002900000003"),
                columns: new[] { "BranchId", "Status" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555501"), "Available" });

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003000000002"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

            migrationBuilder.UpdateData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003000000003"),
                column: "BranchId",
                value: new Guid("55555555-5555-5555-5555-555555555501"));

                        migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555502"));

            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555503"));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222201"),
                columns: new[] { "Category", "CreatedAt", "Description", "IsFeatured", "Publisher", "Title" },
                values: new object[] { "V─ân hß╗ìc", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tß║¡p truyß╗çn ngß║»n ti├¬u biß╗âu cß╗ºa Nam Cao vß╗ü ng╞░ß╗¥i n├┤ng d├ón bß╗ï tha h├│a trong x├ú hß╗Öi c┼⌐, nß╗òi bß║¡t vß╗¢i bi kß╗ïch Ch├¡ Ph├¿o v├á kh├ít vß╗ìng l├ám ng╞░ß╗¥i l╞░╞íng thiß╗çn.", false, "NXB V─ân hß╗ìc", "Ch├¡ Ph├¿o" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222202"),
                columns: new[] { "Author", "Category", "CreatedAt", "Description", "Publisher", "Title" },
                values: new object[] { "T├┤ Ho├ái", "V─ân hß╗ìc", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Truyß╗çn ─æß╗ông thoß║íi kinh ─æiß╗ân cß╗ºa T├┤ Ho├ái kß╗â vß╗ü h├ánh tr├¼nh phi├¬u l╞░u cß╗ºa Dß║┐ M├¿n qua thß║┐ giß╗¢i lo├ái vß║¡t, gß╗¡i gß║»m b├ái hß╗ìc vß╗ü l├▓ng nh├ón ├íi v├á l├╜ t╞░ß╗ƒng sß╗æng.", "NXB Kim ─Éß╗ông", "Dß║┐ M├¿n phi├¬u l╞░u k├╜" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222203"),
                columns: new[] { "Author", "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Nguyß╗àn Du", "V─ân hß╗ìc", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kiß╗çt t├íc th╞í N├┤m cß╗ºa Nguyß╗àn Du xoay quanh cuß╗Öc ─æß╗¥i Th├║y Kiß╗üu, phß║ún ├ính th├ón phß║¡n con ng╞░ß╗¥i v├á kh├ít vß╗ìng c├┤ng l├╜, t├¼nh y├¬u, tß╗▒ do.", "Truyß╗çn Kiß╗üu (The Tale of Kiß╗üu)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222204"),
                columns: new[] { "Author", "Category", "CreatedAt", "Description", "Publisher", "Title" },
                values: new object[] { "Nguyß╗àn Nhß║¡t ├ünh", "V─ân hß╗ìc", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tiß╗âu thuyß║┐t tuß╗òi th╞í cß╗ºa Nguyß╗àn Nhß║¡t ├ünh vß╗ü l├áng qu├¬ ngh├¿o, t├¼nh anh em v├á nhß╗»ng rung ─æß╗Öng ─æß║ºu ─æß╗¥i trong trß║╗o.", "NXB Trß║╗", "T├┤i thß║Ñy hoa v├áng tr├¬n cß╗Å xanh" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222205"),
                columns: new[] { "Author", "Category", "CreatedAt", "Description", "IsFeatured", "Publisher", "Title" },
                values: new object[] { "Nguyß╗àn Nhß║¡t ├ünh", "V─ân hß╗ìc", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tiß╗âu thuyß║┐t Nguyß╗àn Nhß║¡t ├ünh vß╗ü mß╗æi t├¼nh ─æ╞ín ph╞░╞íng cß╗ºa Ngß║ín d├ánh cho H├á Lan, gß║»n vß╗¢i mß╗Öt l├áng qu├¬ v├á tuß╗òi trß║╗ nhiß╗üu tiß║┐c nuß╗æi.", false, "NXB Trß║╗", "Mß║»t biß║┐c" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222206"),
                columns: new[] { "Author", "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Nguyß╗àn Nhß║¡t ├ünh", "V─ân hß╗ìc", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "T├íc phß║⌐m Nguyß╗àn Nhß║¡t ├ünh kß╗â vß╗ü nh├│m bß║ín nhß╗Å mong lß╗¢n l├¬n, rß╗ôi khi lß╗¢n lß║íi muß╗æn trß╗ƒ vß╗ü tuß╗òi th╞í hß╗ôn nhi├¬n.", "Cho t├┤i xin mß╗Öt v├⌐ ─æi tuß╗òi th╞í (Ticket to Childhood)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222207"),
                columns: new[] { "Category", "CreatedAt", "Description" },
                values: new object[] { "Lß╗ïch sß╗¡", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tiß╗âu sß╗¡ cß╗ºa William J. Duiker vß╗ü Chß╗º tß╗ïch Hß╗ô Ch├¡ Minh, dß╗▒a tr├¬n nhiß╗üu nguß╗ôn t╞░ liß╗çu quß╗æc tß║┐, tß╗½ tuß╗òi th╞í ─æß║┐n vai tr├▓ l├únh ─æß║ío c├ích mß║íng Viß╗çt Nam." });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222208"),
                columns: new[] { "Category", "CreatedAt", "Description" },
                values: new object[] { "Lß╗ïch sß╗¡", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nghi├¬n cß╗⌐u tiß╗âu sß╗¡ cß╗ºa Pierre Brocheux, khß║»c hß╗ìa Hß╗ô Ch├¡ Minh trong bß╗æi cß║únh lß╗ïch sß╗¡ Viß╗çt Nam v├á phong tr├áo cß╗Öng sß║ún quß╗æc tß║┐ thß║┐ kß╗╖ XX." });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222209"),
                columns: new[] { "Author", "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Hß╗ô Ch├¡ Minh", "Lß╗ïch sß╗¡", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tß║¡p th╞í Nhß║¡t k├╜ trong t├╣ cß╗ºa Hß╗ô Ch├¡ Minh, ─æ╞░ß╗úc s├íng t├íc trong thß╗¥i gian bß╗ï giam giß╗» tß║íi Trung Quß╗æc, thß╗â hiß╗çn tinh thß║ºn ki├¬n c╞░ß╗¥ng v├á t├¼nh y├¬u thi├¬n nhi├¬n.", "Nhß║¡t k├╜ trong t├╣ (Prison Diary)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222210"),
                columns: new[] { "Category", "CreatedAt", "Description", "IsFeatured" },
                values: new object[] { "Lß╗ïch sß╗¡", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "C├┤ng tr├¼nh cß╗ºa Sophie Quinn-Judge tß║¡p trung v├áo giai ─æoß║ín 1919ΓÇô1941, g├│p phß║ºn l├ám r├╡ nhß╗»ng n─âm ├¡t ─æ╞░ß╗úc biß║┐t ─æß║┐n trong cuß╗Öc ─æß╗¥i Hß╗ô Ch├¡ Minh.", false });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222211"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Khoa hß╗ìc tß╗▒ nhi├¬n", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "T├íc phß║⌐m phß╗ò biß║┐n khoa hß╗ìc cß╗ºa Stephen Hawking vß╗ü v┼⌐ trß╗Ñ hß╗ìc, hß╗æ ─æen, thß╗¥i gian v├á nguß╗ôn gß╗æc v┼⌐ trß╗Ñ.", "L╞░ß╗úc sß╗¡ thß╗¥i gian (A Brief History of Time)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222212"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Khoa hß╗ìc tß╗▒ nhi├¬n", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "T├íc phß║⌐m nß╗ün tß║úng cß╗ºa Charles Darwin tr├¼nh b├áy thuyß║┐t chß╗ìn lß╗ìc tß╗▒ nhi├¬n v├á c├ích c├íc lo├ái tiß║┐n h├│a qua thß╗¥i gian.", "Nguß╗ôn gß╗æc c├íc lo├ái (On the Origin of Species)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222213"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Khoa hß╗ìc tß╗▒ nhi├¬n", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bill Bryson dß║½n ng╞░ß╗¥i ─æß╗ìc qua nhß╗»ng c├óu hß╗Åi lß╗¢n cß╗ºa khoa hß╗ìc, tß╗½ Vß╗Ñ nß╗ò lß╗¢n ─æß║┐n sß╗▒ sß╗æng, bß║▒ng lß╗æi kß╗â chuyß╗çn d├¡ dß╗Åm, dß╗à hiß╗âu.", "L╞░ß╗úc sß╗¡ vß║ín vß║¡t (A Short History of Nearly Everything)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222214"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Khoa hß╗ìc tß╗▒ nhi├¬n", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cuß╗æn s├ích cß╗ºa Carl Sagan ─æ╞░a ─æß╗Öc giß║ú kh├ím ph├í v┼⌐ trß╗Ñ, sß╗▒ sß╗æng v├á vß╗ï tr├¡ cß╗ºa con ng╞░ß╗¥i trong d├▓ng chß║úy tiß║┐n h├│a tri thß╗⌐c.", "V┼⌐ trß╗Ñ (Cosmos)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222215"),
                columns: new[] { "Category", "CreatedAt", "Description", "IsFeatured", "Title" },
                values: new object[] { "Kß╗╣ n─âng sß╗æng", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "S├ích kß╗╣ n─âng kinh ─æiß╗ân cß╗ºa Dale Carnegie vß╗ü giao tiß║┐p, ß╗⌐ng xß╗¡, x├óy dß╗▒ng quan hß╗ç v├á ß║únh h╞░ß╗ƒng t├¡ch cß╗▒c ─æß║┐n ng╞░ß╗¥i kh├íc.", false, "─Éß║»c nh├ón t├óm (How to Win Friends and Influence People)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222216"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Kß╗╣ n─âng sß╗æng", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sean Covey chuyß╗ân h├│a 7 th├│i quen th├ánh ─æß║ít th├ánh lß╗¥i khuy├¬n gß║ºn g┼⌐i cho tuß╗òi teen vß╗ü hß╗ìc tß║¡p, quan hß╗ç v├á ─æß╗ïnh h╞░ß╗¢ng t╞░╞íng lai.", "7 th├│i quen cß╗ºa bß║ín trß║╗ th├ánh ─æß║ít (The 7 Habits of Highly Effective Teens)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222217"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Kß╗╣ n─âng sß╗æng", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Robert Kiyosaki kß╗â c├óu chuyß╗çn hai ng╞░ß╗¥i cha vß╗¢i hai c├ích nh├¼n vß╗ü tiß╗ün bß║íc, nhß║Ñn mß║ính gi├ío dß╗Ñc t├ái ch├¡nh v├á t╞░ duy ─æß║ºu t╞░.", "Cha gi├áu cha ngh├¿o (Rich Dad Poor Dad)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222218"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Kß╗╣ n─âng sß╗æng", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "James Clear tr├¼nh b├áy ph╞░╞íng ph├íp x├óy dß╗▒ng th├│i quen tß╗æt v├á loß║íi bß╗Å th├│i quen xß║Ñu bß║▒ng nhß╗»ng thay ─æß╗òi nhß╗Å, c├│ hß╗ç thß╗æng.", "Thay ─æß╗òi t├¡ hon, hiß╗çu quß║ú bß║Ñt ngß╗¥ (Atomic Habits)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222219"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "C├┤ng nghß╗ç th├┤ng tin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Robert C. Martin chia sß║╗ nguy├¬n tß║»c viß║┐t m├ú nguß╗ôn dß╗à ─æß╗ìc, dß╗à bß║úo tr├¼, k├¿m nhiß╗üu v├¡ dß╗Ñ refactoring thß╗▒c tß║┐.", "Clean Code ΓÇô M├ú sß║ích v├á nghß╗ç thuß║¡t ph├ít triß╗ân phß║ºn mß╗üm" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222220"),
                columns: new[] { "Category", "CreatedAt", "Description", "IsFeatured", "Title" },
                values: new object[] { "C├┤ng nghß╗ç th├┤ng tin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Andrew Hunt v├á David Thomas ─æ├║c kß║┐t th├│i quen, nguy├¬n l├╜ v├á c├┤ng cß╗Ñ gi├║p lß║¡p tr├¼nh vi├¬n l├ám viß╗çc chuy├¬n nghiß╗çp, th├¡ch ß╗⌐ng nhanh.", false, "Lß║¡p tr├¼nh vi├¬n chuy├¬n nghiß╗çp (The Pragmatic Programmer)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222221"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "C├┤ng nghß╗ç th├┤ng tin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nh├│m GoF giß╗¢i thiß╗çu 23 mß║½u thiß║┐t kß║┐ h╞░ß╗¢ng ─æß╗æi t╞░ß╗úng kinh ─æiß╗ân, c├ích ├íp dß╗Ñng v├á ─æ├ính ─æß╗òi khi x├óy dß╗▒ng phß║ºn mß╗üm.", "Design Patterns ΓÇô Nhß╗»ng mß║½u thiß║┐t kß║┐ h╞░ß╗¢ng ─æß╗æi t╞░ß╗úng" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "C├┤ng nghß╗ç th├┤ng tin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Gi├ío tr├¼nh thuß║¡t to├ín to├án diß╗çn cß╗ºa CLRS, tr├¼nh b├áy nß╗ün tß║úng l├╜ thuyß║┐t v├á nhiß╗üu thuß║¡t to├ín quan trß╗ìng k├¿m ph├ón t├¡ch ─æß╗Ö phß╗⌐c tß║íp.", "Cß║Ñu tr├║c dß╗» liß╗çu v├á giß║úi thuß║¡t (Introduction to Algorithms)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222223"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "C├┤ng nghß╗ç th├┤ng tin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Gene Kim v├á cß╗Öng sß╗▒ kß╗â c├óu chuyß╗çn vß╗ü mß╗Öt doanh nghiß╗çp ─æang gß║╖p khß╗ºng hoß║úng IT, qua ─æ├│ minh hß╗ìa DevOps, Lean v├á quß║ún trß╗ï luß╗ông c├┤ng viß╗çc.", "Dß╗▒ ├ín Ph╞░ß╗úng Ho├áng (The Phoenix Project)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222224"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Nghß╗ç thuß║¡t", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "T├íc phß║⌐m kinh ─æiß╗ân cß╗ºa E. H. Gombrich vß╗ü lß╗ïch sß╗¡ nghß╗ç thuß║¡t thß║┐ giß╗¢i, tß╗½ tranh hang ─æß╗Öng ─æß║┐n nghß╗ç thuß║¡t hiß╗çn ─æß║íi.", "C├óu chuyß╗çn nghß╗ç thuß║¡t (The Story of Art)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222225"),
                columns: new[] { "Category", "CreatedAt", "Description", "IsFeatured", "Title" },
                values: new object[] { "Nghß╗ç thuß║¡t", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "James Gurney h╞░ß╗¢ng dß║½n hß╗ìa s─⌐ quan s├ít v├á sß╗¡ dß╗Ñng m├áu sß║»c, ├ính s├íng trong vß║╜ tranh thß╗▒c tß║┐ v├á minh hß╗ìa.", false, "M├áu sß║»c v├á ├ính s├íng (Color and Light)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222226"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Nghß╗ç thuß║¡t", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "John Berger ph├ón t├¡ch c├ích con ng╞░ß╗¥i nh├¼n v├á cß║úm nhß║¡n h├¼nh ß║únh, mß╗æi quan hß╗ç giß╗»a nghß╗ç thuß║¡t, quß║úng c├ío v├á quyß╗ün lß╗▒c.", "C├ích nh├¼n sß╗▒ vß║¡t (Ways of Seeing)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222227"),
                columns: new[] { "Category", "CreatedAt", "Description" },
                values: new object[] { "Danh nh├ón", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tiß╗âu sß╗¡ Steve Jobs cß╗ºa Walter Isaacson dß╗▒a tr├¬n nhiß╗üu cuß╗Öc phß╗Ång vß║Ñn, t├íi hiß╗çn con ng╞░ß╗¥i v├á di sß║ún cß╗ºa nh├á ─æß╗ông s├íng lß║¡p Apple." });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222228"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Danh nh├ón", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Walter Isaacson kß╗â vß╗ü cuß╗Öc ─æß╗¥i Albert Einstein, tß╗½ nhß╗»ng n─âm thi├¬n t├ái vß║¡t l├╜ ─æß║┐n vai tr├▓ c├┤ng d├ón v├á nh├á hoß║ít ─æß╗Öng h├▓a b├¼nh.", "Einstein: Cuß╗Öc ─æß╗¥i v├á v┼⌐ trß╗Ñ (Einstein: His Life and Universe)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222229"),
                columns: new[] { "Category", "CreatedAt", "Description" },
                values: new object[] { "Danh nh├ón", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tiß╗âu sß╗¡ cß╗ºa Walter Isaacson vß╗ü Leonardo da Vinci, ng╞░ß╗¥i nghß╗ç s─⌐ ΓÇô nh├á ph├ít minh ΓÇô nh├á khoa hß╗ìc vß╗¢i tr├¡ t├▓ m├▓ bß║Ñt tß║¡n." });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222230"),
                columns: new[] { "Category", "CreatedAt", "Description", "Title" },
                values: new object[] { "Danh nh├ón", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tiß╗âu sß╗¡ cß╗ºa Susan Quinn vß╗ü Marie Curie, nh├á khoa hß╗ìc ti├¬n phong vß╗¢i hai giß║úi Nobel v├á cuß╗Öc ─æß╗¥i nghi├¬n cß╗⌐u ph├│ng xß║í ─æß║ºy thß╗¡ th├ích.", "Marie Curie: Mß╗Öt cuß╗Öc ─æß╗¥i (Marie Curie: A Life)" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555501"),
                columns: new[] { "Address", "Name" },
                values: new object[] { "Sß╗æ 1 ─Éß║íi Cß╗ô Viß╗çt, H├á Nß╗Öi", "Chi nh├ính Trung t├óm" });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444401"),
                columns: new[] { "AreaCode", "Description", "Name" },
                values: new object[] { "Khu A ΓÇô Kß╗ç VH01", "T├íc phß║⌐m v─ân hß╗ìc, truyß╗çn ngß║»n, th╞í ca Viß╗çt Nam.", "V─ân hß╗ìc Viß╗çt Nam" });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444402"),
                columns: new[] { "AreaCode", "Description", "Name" },
                values: new object[] { "Khu B ΓÇô Kß╗ç KH02", "To├ín, l├╜, h├│a, sinh v├á s├ích tham khß║úo khoa hß╗ìc.", "Khoa hß╗ìc tß╗▒ nhi├¬n" });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444403"),
                columns: new[] { "AreaCode", "Description", "Name" },
                values: new object[] { "Khu A ΓÇô Kß╗ç KN03", "Ph├ít triß╗ân bß║ún th├ón, giao tiß║┐p, t├ái ch├¡nh c├í nh├ón.", "Kß╗╣ n─âng sß╗æng" });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444404"),
                columns: new[] { "AreaCode", "Description", "Name" },
                values: new object[] { "Khu C ΓÇô Kß╗ç BH04", "S├ích vß╗ü Chß╗º tß╗ïch Hß╗ô Ch├¡ Minh, lß╗ïch sß╗¡ v├á truyß╗ün thß╗æng c├ích mß║íng.", "Tß╗º s├ích B├íc Hß╗ô" });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444405"),
                columns: new[] { "AreaCode", "Description", "Name" },
                values: new object[] { "Khu B ΓÇô Kß╗ç ST05", "C├┤ng nghß╗ç, kß╗╣ thuß║¡t, tin hß╗ìc v├á c├íc dß╗▒ ├ín s├íng tß║ío.", "STEM & S├íng tß║ío" });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444406"),
                columns: new[] { "AreaCode", "Description", "Name" },
                values: new object[] { "Khu C ΓÇô Kß╗ç NT06", "Hß╗Öi hß╗ìa, ├óm nhß║íc, thiß║┐t kß║┐ v├á mß╗╣ thuß║¡t ß╗⌐ng dß╗Ñng.", "Nghß╗ç thuß║¡t" });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444407"),
                columns: new[] { "AreaCode", "Description", "Name" },
                values: new object[] { "Khu A ΓÇô Kß╗ç DN07", "Tiß╗âu sß╗¡, c├óu chuyß╗çn vß╗ü c├íc danh nh├ón v├á nh├á khoa hß╗ìc.", "Danh nh├ón thß║┐ giß╗¢i" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111101"),
                column: "Name",
                value: "Nguyß╗àn V─ân An");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111102"),
                column: "Name",
                value: "Trß║ºn Thß╗ï B├¼nh");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111103"),
                column: "Name",
                value: "L├¬ V─ân C╞░ß╗¥ng");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111104"),
                column: "Name",
                value: "Quß║ún trß╗ï vi├¬n");
        }
    }
}
