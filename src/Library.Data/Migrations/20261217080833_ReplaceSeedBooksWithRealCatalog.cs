using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Library.Data.Migrations
{
    /// <inheritdoc />
    public partial class ReplaceSeedBooksWithRealCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333301"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333302"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333303"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333304"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333305"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333306"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333307"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333308"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333309"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333310"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333311"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333312"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333313"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333314"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333315"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333316"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333317"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333318"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333319"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333320"));

            migrationBuilder.AddColumn<string>(
                name: "CoverImageUrl",
                table: "Books",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PreviewPageCount",
                table: "Books",
                type: "integer",
                nullable: false,
                defaultValue: 5);

            migrationBuilder.AddColumn<string>(
                name: "PreviewPdfUrl",
                table: "Books",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.InsertData(
                table: "BookCopies",
                columns: new[] { "Id", "BookId", "Status" },
                values: new object[,]
                {
                    { new Guid("33333333-3333-3333-3333-000100000001"), new Guid("22222222-2222-2222-2222-222222222201"), "Available" },
                    { new Guid("33333333-3333-3333-3333-000100000002"), new Guid("22222222-2222-2222-2222-222222222201"), "Available" },
                    { new Guid("33333333-3333-3333-3333-000100000003"), new Guid("22222222-2222-2222-2222-222222222201"), "Available" },
                    { new Guid("33333333-3333-3333-3333-000200000001"), new Guid("22222222-2222-2222-2222-222222222202"), "Available" },
                    { new Guid("33333333-3333-3333-3333-000200000002"), new Guid("22222222-2222-2222-2222-222222222202"), "Available" },
                    { new Guid("33333333-3333-3333-3333-000200000003"), new Guid("22222222-2222-2222-2222-222222222202"), "Available" },
                    { new Guid("33333333-3333-3333-3333-000300000001"), new Guid("22222222-2222-2222-2222-222222222203"), "Available" },
                    { new Guid("33333333-3333-3333-3333-000300000002"), new Guid("22222222-2222-2222-2222-222222222203"), "Available" },
                    { new Guid("33333333-3333-3333-3333-000300000003"), new Guid("22222222-2222-2222-2222-222222222203"), "Available" },
                    { new Guid("33333333-3333-3333-3333-000400000001"), new Guid("22222222-2222-2222-2222-222222222204"), "Available" },
                    { new Guid("33333333-3333-3333-3333-000400000002"), new Guid("22222222-2222-2222-2222-222222222204"), "Available" },
                    { new Guid("33333333-3333-3333-3333-000400000003"), new Guid("22222222-2222-2222-2222-222222222204"), "Available" },
                    { new Guid("33333333-3333-3333-3333-000500000001"), new Guid("22222222-2222-2222-2222-222222222205"), "Available" },
                    { new Guid("33333333-3333-3333-3333-000500000002"), new Guid("22222222-2222-2222-2222-222222222205"), "Available" },
                    { new Guid("33333333-3333-3333-3333-000500000003"), new Guid("22222222-2222-2222-2222-222222222205"), "Available" },
                    { new Guid("33333333-3333-3333-3333-000600000001"), new Guid("22222222-2222-2222-2222-222222222206"), "Available" },
                    { new Guid("33333333-3333-3333-3333-000600000002"), new Guid("22222222-2222-2222-2222-222222222206"), "Available" },
                    { new Guid("33333333-3333-3333-3333-000600000003"), new Guid("22222222-2222-2222-2222-222222222206"), "Available" },
                    { new Guid("33333333-3333-3333-3333-000700000001"), new Guid("22222222-2222-2222-2222-222222222207"), "Available" },
                    { new Guid("33333333-3333-3333-3333-000700000002"), new Guid("22222222-2222-2222-2222-222222222207"), "Available" },
                    { new Guid("33333333-3333-3333-3333-000700000003"), new Guid("22222222-2222-2222-2222-222222222207"), "Available" },
                    { new Guid("33333333-3333-3333-3333-000800000001"), new Guid("22222222-2222-2222-2222-222222222208"), "Available" },
                    { new Guid("33333333-3333-3333-3333-000800000002"), new Guid("22222222-2222-2222-2222-222222222208"), "Available" },
                    { new Guid("33333333-3333-3333-3333-000800000003"), new Guid("22222222-2222-2222-2222-222222222208"), "Available" },
                    { new Guid("33333333-3333-3333-3333-000900000001"), new Guid("22222222-2222-2222-2222-222222222209"), "Available" },
                    { new Guid("33333333-3333-3333-3333-000900000002"), new Guid("22222222-2222-2222-2222-222222222209"), "Available" },
                    { new Guid("33333333-3333-3333-3333-000900000003"), new Guid("22222222-2222-2222-2222-222222222209"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001000000001"), new Guid("22222222-2222-2222-2222-222222222210"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001000000002"), new Guid("22222222-2222-2222-2222-222222222210"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001000000003"), new Guid("22222222-2222-2222-2222-222222222210"), "Available" }
                });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222201"),
                columns: new[] { "Author", "Category", "CoverImageUrl", "CoverTheme", "Description", "Isbn", "PageCount", "PreviewPageCount", "PreviewPdfUrl", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[] { "Nam Cao", "Văn học", "/images/covers/chi-pheo.jpg", "architecture", "Tập truyện ngắn tiêu biểu của Nam Cao về người nông dân bị tha hóa trong xã hội cũ, nổi bật với bi kịch Chí Phèo và khát vọng làm người lương thiện.", "9786049761249", 326, 5, "/previews/chi-pheo.pdf", 2019, "NXB Văn học", new Guid("44444444-4444-4444-4444-444444444401"), "Chí Phèo" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222202"),
                columns: new[] { "Author", "Category", "CoverImageUrl", "CoverTheme", "Description", "Isbn", "PageCount", "PreviewPageCount", "PreviewPdfUrl", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[] { "Tô Hoài", "Văn học", "/images/covers/de-men-phieu-luu-ky.jpg", "economy", "Truyện đồng thoại kinh điển của Tô Hoài kể về hành trình phiêu lưu của Dế Mèn qua thế giới loài vật, gửi gắm bài học về lòng nhân ái và lý tưởng sống.", "9786042030540", 192, 5, "/previews/de-men-phieu-luu-ky.pdf", 2019, "NXB Kim Đồng", new Guid("44444444-4444-4444-4444-444444444401"), "Dế Mèn phiêu lưu ký" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222203"),
                columns: new[] { "Author", "Category", "CoverImageUrl", "CoverTheme", "Description", "Isbn", "PageCount", "PreviewPageCount", "PreviewPdfUrl", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[] { "Nguyễn Du", "Văn học", "/images/covers/truyen-kieu.jpg", "architecture", "Kiệt tác thơ Nôm của Nguyễn Du xoay quanh cuộc đời Thúy Kiều, phản ánh thân phận con người và khát vọng công lý, tình yêu, tự do.", "9780394483993", 166, 5, "/previews/truyen-kieu.pdf", 1973, "Vintage Books", new Guid("44444444-4444-4444-4444-444444444401"), "Truyện Kiều (The Tale of Kiều)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222204"),
                columns: new[] { "Author", "Category", "CoverImageUrl", "CoverTheme", "Description", "Isbn", "PageCount", "PreviewPageCount", "PreviewPdfUrl", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[] { "Nguyễn Nhật Ánh", "Văn học", "/images/covers/toi-thay-hoa-vang-tren-co-xanh.jpg", "economy", "Tiểu thuyết tuổi thơ của Nguyễn Nhật Ánh về làng quê nghèo, tình anh em và những rung động đầu đời trong trẻo.", "9786041158023", 376, 5, "/previews/toi-thay-hoa-vang-tren-co-xanh.pdf", 2018, "NXB Trẻ", new Guid("44444444-4444-4444-4444-444444444401"), "Tôi thấy hoa vàng trên cỏ xanh" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222205"),
                columns: new[] { "Author", "Category", "CoverImageUrl", "CoverTheme", "Description", "Isbn", "PageCount", "PreviewPageCount", "PreviewPdfUrl", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[] { "Nguyễn Nhật Ánh", "Văn học", "/images/covers/mat-biec.jpg", "architecture", "Tiểu thuyết Nguyễn Nhật Ánh về mối tình đơn phương của Ngạn dành cho Hà Lan, gắn với một làng quê và tuổi trẻ nhiều tiếc nuối.", "9786041005143", 234, 5, "/previews/mat-biec.pdf", 2013, "NXB Trẻ", new Guid("44444444-4444-4444-4444-444444444401"), "Mắt biếc" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222206"),
                columns: new[] { "Author", "Category", "CoverImageUrl", "CoverTheme", "Description", "Isbn", "PageCount", "PreviewPageCount", "PreviewPdfUrl", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[] { "Nguyễn Nhật Ánh", "Văn học", "/images/covers/cho-toi-xin-mot-ve-di-tuoi-tho.jpg", "economy", "Tác phẩm Nguyễn Nhật Ánh kể về nhóm bạn nhỏ mong lớn lên, rồi khi lớn lại muốn trở về tuổi thơ hồn nhiên.", "9780715649824", null, 5, "/previews/cho-toi-xin-mot-ve-di-tuoi-tho.pdf", 2001, "Gerald Duckworth & Co Ltd", new Guid("44444444-4444-4444-4444-444444444401"), "Cho tôi xin một vé đi tuổi thơ (Ticket to Childhood)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222207"),
                columns: new[] { "Author", "Category", "CoverImageUrl", "CoverTheme", "Description", "Isbn", "PageCount", "PreviewPageCount", "PreviewPdfUrl", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[] { "William J. Duiker", "Lịch sử", "/images/covers/ho-chi-minh-a-life.jpg", "architecture", "Tiểu sử của William J. Duiker về Chủ tịch Hồ Chí Minh, dựa trên nhiều nguồn tư liệu quốc tế, từ tuổi thơ đến vai trò lãnh đạo cách mạng Việt Nam.", "9780786887019", 695, 5, "/previews/ho-chi-minh-a-life.pdf", 2000, "Hyperion", new Guid("44444444-4444-4444-4444-444444444404"), "Ho Chi Minh: A Life" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222208"),
                columns: new[] { "Author", "Category", "CoverImageUrl", "Description", "Isbn", "PageCount", "PreviewPageCount", "PreviewPdfUrl", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[] { "Pierre Brocheux", "Lịch sử", "/images/covers/ho-chi-minh-a-biography.jpg", "Nghiên cứu tiểu sử của Pierre Brocheux, khắc họa Hồ Chí Minh trong bối cảnh lịch sử Việt Nam và phong trào cộng sản quốc tế thế kỷ XX.", "9780521850629", 288, 5, "/previews/ho-chi-minh-a-biography.pdf", 2007, "Cambridge University Press", new Guid("44444444-4444-4444-4444-444444444404"), "Ho Chi Minh: A Biography" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222209"),
                columns: new[] { "Author", "Category", "CoverImageUrl", "Description", "Isbn", "PageCount", "PreviewPageCount", "PreviewPdfUrl", "PublishYear", "Publisher", "Title" },
                values: new object[] { "Hồ Chí Minh", "Lịch sử", "/images/covers/prison-diary.jpg", "Tập thơ Nhật ký trong tù của Hồ Chí Minh, được sáng tác trong thời gian bị giam giữ tại Trung Quốc, thể hiện tinh thần kiên cường và tình yêu thiên nhiên.", "9780552671651", 103, 5, "/previews/prison-diary.pdf", 1971, "Bantam", "Nhật ký trong tù (Prison Diary)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222210"),
                columns: new[] { "Author", "Category", "CoverImageUrl", "CoverTheme", "Description", "Isbn", "PageCount", "PreviewPageCount", "PreviewPdfUrl", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[] { "Sophie Quinn-Judge", "Lịch sử", "/images/covers/ho-chi-minh-missing-years.jpg", "economy", "Công trình của Sophie Quinn-Judge tập trung vào giai đoạn 1919–1941, góp phần làm rõ những năm ít được biết đến trong cuộc đời Hồ Chí Minh.", "9781850656586", 356, 5, "/previews/ho-chi-minh-missing-years.pdf", 2003, "C. Hurst & Co.", new Guid("44444444-4444-4444-4444-444444444404"), "Ho Chi Minh: The Missing Years" });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "Category", "CoverImageUrl", "CoverTheme", "Description", "Isbn", "PageCount", "PreviewPageCount", "PreviewPdfUrl", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[,]
                {
                    { new Guid("22222222-2222-2222-2222-222222222211"), "Stephen Hawking", "Khoa học tự nhiên", "/images/covers/a-brief-history-of-time.jpg", "science", "Tác phẩm phổ biến khoa học của Stephen Hawking về vũ trụ học, hố đen, thời gian và nguồn gốc vũ trụ.", "9780553173253", 198, 5, "/previews/a-brief-history-of-time.pdf", 1988, "Bantam Books", new Guid("44444444-4444-4444-4444-444444444402"), "Lược sử thời gian (A Brief History of Time)" },
                    { new Guid("22222222-2222-2222-2222-222222222212"), "Charles Darwin", "Khoa học tự nhiên", "/images/covers/on-the-origin-of-species.jpg", "science", "Tác phẩm nền tảng của Charles Darwin trình bày thuyết chọn lọc tự nhiên và cách các loài tiến hóa qua thời gian.", "9780486450063", 384, 5, "/previews/on-the-origin-of-species.pdf", 2006, "Dover Publications", new Guid("44444444-4444-4444-4444-444444444402"), "Nguồn gốc các loài (On the Origin of Species)" },
                    { new Guid("22222222-2222-2222-2222-222222222213"), "Bill Bryson", "Khoa học tự nhiên", "/images/covers/a-short-history-of-nearly-everything.jpg", "science", "Bill Bryson dẫn người đọc qua những câu hỏi lớn của khoa học, từ Vụ nổ lớn đến sự sống, bằng lối kể chuyện dí dỏm, dễ hiểu.", "9780767908184", 544, 5, "/previews/a-short-history-of-nearly-everything.pdf", 2003, "Broadway Books", new Guid("44444444-4444-4444-4444-444444444402"), "Lược sử vạn vật (A Short History of Nearly Everything)" },
                    { new Guid("22222222-2222-2222-2222-222222222214"), "Carl Sagan", "Khoa học tự nhiên", "/images/covers/cosmos.jpg", "science", "Cuốn sách của Carl Sagan đưa độc giả khám phá vũ trụ, sự sống và vị trí của con người trong dòng chảy tiến hóa tri thức.", "9780394502946", 365, 5, "/previews/cosmos.pdf", 1980, "Random House", new Guid("44444444-4444-4444-4444-444444444402"), "Vũ trụ (Cosmos)" },
                    { new Guid("22222222-2222-2222-2222-222222222215"), "Dale Carnegie", "Kỹ năng sống", "/images/covers/how-to-win-friends.jpg", "economy", "Sách kỹ năng kinh điển của Dale Carnegie về giao tiếp, ứng xử, xây dựng quan hệ và ảnh hưởng tích cực đến người khác.", "9780762462018", 288, 5, "/previews/how-to-win-friends.pdf", 1936, "Simon & Schuster", new Guid("44444444-4444-4444-4444-444444444403"), "Đắc nhân tâm (How to Win Friends and Influence People)" },
                    { new Guid("22222222-2222-2222-2222-222222222216"), "Sean Covey", "Kỹ năng sống", "/images/covers/7-habits-teens.jpg", "economy", "Sean Covey chuyển hóa 7 thói quen thành đạt thành lời khuyên gần gũi cho tuổi teen về học tập, quan hệ và định hướng tương lai.", "9780684856094", 268, 5, "/previews/7-habits-teens.pdf", 1998, "Simon & Schuster", new Guid("44444444-4444-4444-4444-444444444403"), "7 thói quen của bạn trẻ thành đạt (The 7 Habits of Highly Effective Teens)" },
                    { new Guid("22222222-2222-2222-2222-222222222217"), "Robert T. Kiyosaki", "Kỹ năng sống", "/images/covers/rich-dad-poor-dad.jpg", "economy", "Robert Kiyosaki kể câu chuyện hai người cha với hai cách nhìn về tiền bạc, nhấn mạnh giáo dục tài chính và tư duy đầu tư.", "9781612680194", 336, 5, "/previews/rich-dad-poor-dad.pdf", 2017, "Plata Publishing", new Guid("44444444-4444-4444-4444-444444444403"), "Cha giàu cha nghèo (Rich Dad Poor Dad)" },
                    { new Guid("22222222-2222-2222-2222-222222222218"), "James Clear", "Kỹ năng sống", "/images/covers/atomic-habits.jpg", "economy", "James Clear trình bày phương pháp xây dựng thói quen tốt và loại bỏ thói quen xấu bằng những thay đổi nhỏ, có hệ thống.", "9780735211292", 320, 5, "/previews/atomic-habits.pdf", 2018, "Avery", new Guid("44444444-4444-4444-4444-444444444403"), "Thay đổi tí hon, hiệu quả bất ngờ (Atomic Habits)" },
                    { new Guid("22222222-2222-2222-2222-222222222219"), "Robert C. Martin", "Công nghệ thông tin", "/images/covers/clean-code.jpg", "tech", "Robert C. Martin chia sẻ nguyên tắc viết mã nguồn dễ đọc, dễ bảo trì, kèm nhiều ví dụ refactoring thực tế.", "9780132350884", 464, 5, "/previews/clean-code.pdf", 2008, "Prentice Hall", new Guid("44444444-4444-4444-4444-444444444405"), "Clean Code – Mã sạch và nghệ thuật phát triển phần mềm" },
                    { new Guid("22222222-2222-2222-2222-222222222220"), "Andrew Hunt; David Thomas", "Công nghệ thông tin", "/images/covers/the-pragmatic-programmer.jpg", "architecture", "Andrew Hunt và David Thomas đúc kết thói quen, nguyên lý và công cụ giúp lập trình viên làm việc chuyên nghiệp, thích ứng nhanh.", "9780135957059", 352, 5, "/previews/the-pragmatic-programmer.pdf", 2019, "Addison-Wesley", new Guid("44444444-4444-4444-4444-444444444405"), "Lập trình viên chuyên nghiệp (The Pragmatic Programmer)" },
                    { new Guid("22222222-2222-2222-2222-222222222221"), "Erich Gamma; Richard Helm; Ralph Johnson; John Vlissides", "Công nghệ thông tin", "/images/covers/design-patterns.jpg", "data", "Nhóm GoF giới thiệu 23 mẫu thiết kế hướng đối tượng kinh điển, cách áp dụng và đánh đổi khi xây dựng phần mềm.", "9780201633610", 395, 5, "/previews/design-patterns.pdf", 1994, "Addison-Wesley", new Guid("44444444-4444-4444-4444-444444444405"), "Design Patterns – Những mẫu thiết kế hướng đối tượng" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "Thomas H. Cormen; Charles E. Leiserson; Ronald L. Rivest; Clifford Stein", "Công nghệ thông tin", "/images/covers/introduction-to-algorithms.jpg", "ai", "Giáo trình thuật toán toàn diện của CLRS, trình bày nền tảng lý thuyết và nhiều thuật toán quan trọng kèm phân tích độ phức tạp.", "9780262033848", 1312, 5, "/previews/introduction-to-algorithms.pdf", 2009, "MIT Press", new Guid("44444444-4444-4444-4444-444444444405"), "Cấu trúc dữ liệu và giải thuật (Introduction to Algorithms)" },
                    { new Guid("22222222-2222-2222-2222-222222222223"), "Gene Kim; Kevin Behr; George Spafford", "Công nghệ thông tin", "/images/covers/the-phoenix-project.jpg", "network", "Gene Kim và cộng sự kể câu chuyện về một doanh nghiệp đang gặp khủng hoảng IT, qua đó minh họa DevOps, Lean và quản trị luồng công việc.", "9781942788300", 432, 5, "/previews/the-phoenix-project.pdf", 2018, "IT Revolution Press", new Guid("44444444-4444-4444-4444-444444444405"), "Dự án Phượng Hoàng (The Phoenix Project)" },
                    { new Guid("22222222-2222-2222-2222-222222222224"), "E. H. Gombrich", "Nghệ thuật", "/images/covers/the-story-of-art.jpg", "architecture", "Tác phẩm kinh điển của E. H. Gombrich về lịch sử nghệ thuật thế giới, từ tranh hang động đến nghệ thuật hiện đại.", "9780714832470", 688, 5, "/previews/the-story-of-art.pdf", 1995, "Phaidon Press", new Guid("44444444-4444-4444-4444-444444444406"), "Câu chuyện nghệ thuật (The Story of Art)" },
                    { new Guid("22222222-2222-2222-2222-222222222225"), "James Gurney", "Nghệ thuật", "/images/covers/color-and-light.jpg", "ai", "James Gurney hướng dẫn họa sĩ quan sát và sử dụng màu sắc, ánh sáng trong vẽ tranh thực tế và minh họa.", "9780740797712", 224, 5, "/previews/color-and-light.pdf", 2010, "Andrews McMeel Publishing", new Guid("44444444-4444-4444-4444-444444444406"), "Màu sắc và ánh sáng (Color and Light)" },
                    { new Guid("22222222-2222-2222-2222-222222222226"), "John Berger", "Nghệ thuật", "/images/covers/ways-of-seeing.jpg", "architecture", "John Berger phân tích cách con người nhìn và cảm nhận hình ảnh, mối quan hệ giữa nghệ thuật, quảng cáo và quyền lực.", "9780140135152", 176, 5, "/previews/ways-of-seeing.pdf", 1990, "Penguin Books", new Guid("44444444-4444-4444-4444-444444444406"), "Cách nhìn sự vật (Ways of Seeing)" },
                    { new Guid("22222222-2222-2222-2222-222222222227"), "Walter Isaacson", "Danh nhân", "/images/covers/steve-jobs.jpg", "tech", "Tiểu sử Steve Jobs của Walter Isaacson dựa trên nhiều cuộc phỏng vấn, tái hiện con người và di sản của nhà đồng sáng lập Apple.", "9781451648539", 656, 5, "/previews/steve-jobs.pdf", 2011, "Simon & Schuster", new Guid("44444444-4444-4444-4444-444444444407"), "Steve Jobs" },
                    { new Guid("22222222-2222-2222-2222-222222222228"), "Walter Isaacson", "Danh nhân", "/images/covers/einstein.jpg", "science", "Walter Isaacson kể về cuộc đời Albert Einstein, từ những năm thiên tài vật lý đến vai trò công dân và nhà hoạt động hòa bình.", "9780743264730", 675, 5, "/previews/einstein.pdf", 2007, "Simon & Schuster", new Guid("44444444-4444-4444-4444-444444444407"), "Einstein: Cuộc đời và vũ trụ (Einstein: His Life and Universe)" },
                    { new Guid("22222222-2222-2222-2222-222222222229"), "Walter Isaacson", "Danh nhân", "/images/covers/leonardo-da-vinci.jpg", "architecture", "Tiểu sử của Walter Isaacson về Leonardo da Vinci, người nghệ sĩ – nhà phát minh – nhà khoa học với trí tò mò bất tận.", "9781501139154", 599, 5, "/previews/leonardo-da-vinci.pdf", 2017, "Simon & Schuster", new Guid("44444444-4444-4444-4444-444444444407"), "Leonardo da Vinci" },
                    { new Guid("22222222-2222-2222-2222-222222222230"), "Susan Quinn", "Danh nhân", "/images/covers/marie-curie.jpg", "science", "Tiểu sử của Susan Quinn về Marie Curie, nhà khoa học tiên phong với hai giải Nobel và cuộc đời nghiên cứu phóng xạ đầy thử thách.", "9780201887945", 509, 5, "/previews/marie-curie.pdf", 1995, "Addison-Wesley", new Guid("44444444-4444-4444-4444-444444444407"), "Marie Curie: Một cuộc đời (Marie Curie: A Life)" }
                });

            migrationBuilder.InsertData(
                table: "BookCopies",
                columns: new[] { "Id", "BookId", "Status" },
                values: new object[,]
                {
                    { new Guid("33333333-3333-3333-3333-001100000001"), new Guid("22222222-2222-2222-2222-222222222211"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001100000002"), new Guid("22222222-2222-2222-2222-222222222211"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001100000003"), new Guid("22222222-2222-2222-2222-222222222211"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001200000001"), new Guid("22222222-2222-2222-2222-222222222212"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001200000002"), new Guid("22222222-2222-2222-2222-222222222212"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001200000003"), new Guid("22222222-2222-2222-2222-222222222212"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001300000001"), new Guid("22222222-2222-2222-2222-222222222213"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001300000002"), new Guid("22222222-2222-2222-2222-222222222213"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001300000003"), new Guid("22222222-2222-2222-2222-222222222213"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001400000001"), new Guid("22222222-2222-2222-2222-222222222214"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001400000002"), new Guid("22222222-2222-2222-2222-222222222214"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001400000003"), new Guid("22222222-2222-2222-2222-222222222214"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001500000001"), new Guid("22222222-2222-2222-2222-222222222215"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001500000002"), new Guid("22222222-2222-2222-2222-222222222215"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001500000003"), new Guid("22222222-2222-2222-2222-222222222215"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001600000001"), new Guid("22222222-2222-2222-2222-222222222216"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001600000002"), new Guid("22222222-2222-2222-2222-222222222216"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001600000003"), new Guid("22222222-2222-2222-2222-222222222216"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001700000001"), new Guid("22222222-2222-2222-2222-222222222217"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001700000002"), new Guid("22222222-2222-2222-2222-222222222217"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001700000003"), new Guid("22222222-2222-2222-2222-222222222217"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001800000001"), new Guid("22222222-2222-2222-2222-222222222218"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001800000002"), new Guid("22222222-2222-2222-2222-222222222218"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001800000003"), new Guid("22222222-2222-2222-2222-222222222218"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001900000001"), new Guid("22222222-2222-2222-2222-222222222219"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001900000002"), new Guid("22222222-2222-2222-2222-222222222219"), "Available" },
                    { new Guid("33333333-3333-3333-3333-001900000003"), new Guid("22222222-2222-2222-2222-222222222219"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002000000001"), new Guid("22222222-2222-2222-2222-222222222220"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002000000002"), new Guid("22222222-2222-2222-2222-222222222220"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002000000003"), new Guid("22222222-2222-2222-2222-222222222220"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002100000001"), new Guid("22222222-2222-2222-2222-222222222221"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002100000002"), new Guid("22222222-2222-2222-2222-222222222221"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002100000003"), new Guid("22222222-2222-2222-2222-222222222221"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002200000001"), new Guid("22222222-2222-2222-2222-222222222222"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002200000002"), new Guid("22222222-2222-2222-2222-222222222222"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002200000003"), new Guid("22222222-2222-2222-2222-222222222222"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002300000001"), new Guid("22222222-2222-2222-2222-222222222223"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002300000002"), new Guid("22222222-2222-2222-2222-222222222223"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002300000003"), new Guid("22222222-2222-2222-2222-222222222223"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002400000001"), new Guid("22222222-2222-2222-2222-222222222224"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002400000002"), new Guid("22222222-2222-2222-2222-222222222224"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002400000003"), new Guid("22222222-2222-2222-2222-222222222224"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002500000001"), new Guid("22222222-2222-2222-2222-222222222225"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002500000002"), new Guid("22222222-2222-2222-2222-222222222225"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002500000003"), new Guid("22222222-2222-2222-2222-222222222225"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002600000001"), new Guid("22222222-2222-2222-2222-222222222226"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002600000002"), new Guid("22222222-2222-2222-2222-222222222226"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002600000003"), new Guid("22222222-2222-2222-2222-222222222226"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002700000001"), new Guid("22222222-2222-2222-2222-222222222227"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002700000002"), new Guid("22222222-2222-2222-2222-222222222227"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002700000003"), new Guid("22222222-2222-2222-2222-222222222227"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002800000001"), new Guid("22222222-2222-2222-2222-222222222228"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002800000002"), new Guid("22222222-2222-2222-2222-222222222228"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002800000003"), new Guid("22222222-2222-2222-2222-222222222228"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002900000001"), new Guid("22222222-2222-2222-2222-222222222229"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002900000002"), new Guid("22222222-2222-2222-2222-222222222229"), "Available" },
                    { new Guid("33333333-3333-3333-3333-002900000003"), new Guid("22222222-2222-2222-2222-222222222229"), "Available" },
                    { new Guid("33333333-3333-3333-3333-003000000001"), new Guid("22222222-2222-2222-2222-222222222230"), "Available" },
                    { new Guid("33333333-3333-3333-3333-003000000002"), new Guid("22222222-2222-2222-2222-222222222230"), "Available" },
                    { new Guid("33333333-3333-3333-3333-003000000003"), new Guid("22222222-2222-2222-2222-222222222230"), "Available" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000100000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000100000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000100000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000200000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000200000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000200000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000300000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000300000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000300000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000400000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000400000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000400000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000500000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000500000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000500000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000600000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000600000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000600000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000700000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000700000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000700000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000800000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000800000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000800000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000900000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000900000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-000900000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001000000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001000000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001000000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001100000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001100000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001100000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001200000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001200000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001200000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001300000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001300000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001300000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001400000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001400000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001400000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001500000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001500000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001500000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001600000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001600000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001600000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001700000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001700000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001700000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001800000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001800000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001800000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001900000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001900000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-001900000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002000000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002000000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002000000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002100000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002100000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002100000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002200000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002200000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002200000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002300000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002300000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002300000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002400000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002400000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002400000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002500000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002500000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002500000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002600000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002600000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002600000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002700000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002700000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002700000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002800000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002800000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002800000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002900000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002900000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-002900000003"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003000000001"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003000000002"));

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-003000000003"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222211"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222212"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222213"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222214"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222215"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222216"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222217"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222218"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222219"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222220"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222221"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222223"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222224"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222225"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222226"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222227"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222228"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222229"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222230"));

            migrationBuilder.DropColumn(
                name: "CoverImageUrl",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "PreviewPageCount",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "PreviewPdfUrl",
                table: "Books");

            migrationBuilder.InsertData(
                table: "BookCopies",
                columns: new[] { "Id", "BookId", "Status" },
                values: new object[,]
                {
                    { new Guid("33333333-3333-3333-3333-333333333301"), new Guid("22222222-2222-2222-2222-222222222201"), "Available" },
                    { new Guid("33333333-3333-3333-3333-333333333302"), new Guid("22222222-2222-2222-2222-222222222201"), "Available" },
                    { new Guid("33333333-3333-3333-3333-333333333303"), new Guid("22222222-2222-2222-2222-222222222201"), "Available" },
                    { new Guid("33333333-3333-3333-3333-333333333304"), new Guid("22222222-2222-2222-2222-222222222202"), "Available" },
                    { new Guid("33333333-3333-3333-3333-333333333305"), new Guid("22222222-2222-2222-2222-222222222202"), "Available" },
                    { new Guid("33333333-3333-3333-3333-333333333306"), new Guid("22222222-2222-2222-2222-222222222203"), "Available" },
                    { new Guid("33333333-3333-3333-3333-333333333307"), new Guid("22222222-2222-2222-2222-222222222203"), "Available" },
                    { new Guid("33333333-3333-3333-3333-333333333308"), new Guid("22222222-2222-2222-2222-222222222203"), "Available" },
                    { new Guid("33333333-3333-3333-3333-333333333309"), new Guid("22222222-2222-2222-2222-222222222204"), "Available" },
                    { new Guid("33333333-3333-3333-3333-333333333310"), new Guid("22222222-2222-2222-2222-222222222205"), "Available" },
                    { new Guid("33333333-3333-3333-3333-333333333311"), new Guid("22222222-2222-2222-2222-222222222205"), "Available" },
                    { new Guid("33333333-3333-3333-3333-333333333312"), new Guid("22222222-2222-2222-2222-222222222206"), "Available" },
                    { new Guid("33333333-3333-3333-3333-333333333313"), new Guid("22222222-2222-2222-2222-222222222206"), "Available" },
                    { new Guid("33333333-3333-3333-3333-333333333314"), new Guid("22222222-2222-2222-2222-222222222207"), "Available" },
                    { new Guid("33333333-3333-3333-3333-333333333315"), new Guid("22222222-2222-2222-2222-222222222208"), "Available" },
                    { new Guid("33333333-3333-3333-3333-333333333316"), new Guid("22222222-2222-2222-2222-222222222208"), "Available" },
                    { new Guid("33333333-3333-3333-3333-333333333317"), new Guid("22222222-2222-2222-2222-222222222209"), "Available" },
                    { new Guid("33333333-3333-3333-3333-333333333318"), new Guid("22222222-2222-2222-2222-222222222210"), "Available" },
                    { new Guid("33333333-3333-3333-3333-333333333319"), new Guid("22222222-2222-2222-2222-222222222210"), "Available" },
                    { new Guid("33333333-3333-3333-3333-333333333320"), new Guid("22222222-2222-2222-2222-222222222210"), "Available" }
                });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222201"),
                columns: new[] { "Author", "Category", "CoverTheme", "Description", "Isbn", "PageCount", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[] { "Phạm Hữu Khang", "Công nghệ thông tin", "tech", "Giáo trình nhập môn lập trình C#: cú pháp, kiểu dữ liệu, hướng đối tượng và bài tập thực hành trên .NET.", "9786040000001", 420, 2022, "NXB Bách khoa Hà Nội", new Guid("44444444-4444-4444-4444-444444444405"), "Lập trình C# căn bản" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222202"),
                columns: new[] { "Author", "Category", "CoverTheme", "Description", "Isbn", "PageCount", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[] { "Nguyễn Văn An", "Công nghệ thông tin", "architecture", "Các mô hình kiến trúc phân tán, giao tiếp bất đồng bộ, nhất quán dữ liệu và thiết kế hệ thống chịu lỗi.", "9786040000002", 380, 2023, "NXB Khoa học và Kỹ thuật", new Guid("44444444-4444-4444-4444-444444444405"), "Kiến trúc phần mềm phân tán" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222203"),
                columns: new[] { "Author", "Category", "CoverTheme", "Description", "Isbn", "PageCount", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[] { "Trần Thị Bình", "Công nghệ thông tin", "data", "Mô hình quan hệ, chuẩn hóa, ngôn ngữ SQL và thiết kế cơ sở dữ liệu cho ứng dụng thực tế.", "9786040000003", 350, 2021, "NXB Giáo dục", new Guid("44444444-4444-4444-4444-444444444405"), "Cơ sở dữ liệu" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222204"),
                columns: new[] { "Author", "Category", "CoverTheme", "Description", "Isbn", "PageCount", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[] { "Lê Văn Cường", "Công nghệ thông tin", "network", "Nguyên lý mạng, mô hình TCP/IP, định tuyến, bảo mật và các giao thức phổ biến.", "9786040000004", 400, 2020, "NXB Thông tin và Truyền thông", new Guid("44444444-4444-4444-4444-444444444405"), "Mạng máy tính" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222205"),
                columns: new[] { "Author", "Category", "CoverTheme", "Description", "Isbn", "PageCount", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[] { "Đỗ Minh Dũng", "Công nghệ thông tin", "ai", "Tổng quan trí tuệ nhân tạo, học máy, mạng nơ-ron và ứng dụng trong thực tiễn.", "9786040000005", 460, 2024, "NXB Khoa học và Kỹ thuật", new Guid("44444444-4444-4444-4444-444444444405"), "Trí tuệ nhân tạo" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222206"),
                columns: new[] { "Author", "Category", "CoverTheme", "Description", "Isbn", "PageCount", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[] { "Vũ Thị Em", "Toán học", "math", "Logic, tập hợp, quan hệ, đồ thị và tổ hợp – nền tảng toán học cho khoa học máy tính.", "9786040000006", 300, 2019, "NXB Giáo dục", new Guid("44444444-4444-4444-4444-444444444402"), "Toán rời rạc" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222207"),
                columns: new[] { "Author", "Category", "CoverTheme", "Description", "Isbn", "PageCount", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[] { "Hoàng Văn Phúc", "Khoa học tự nhiên", "science", "Cơ học, nhiệt học, điện từ và quang học với ví dụ minh họa sinh động.", "9786040000007", 320, 2018, "NXB Giáo dục", new Guid("44444444-4444-4444-4444-444444444402"), "Vật lý đại cương" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222208"),
                columns: new[] { "Author", "Category", "Description", "Isbn", "PageCount", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[] { "Ngô Thị Giang", "Kinh tế", "Các khái niệm kinh tế vĩ mô, chính sách tài khóa, tiền tệ và mô hình tăng trưởng.", "9786040000008", 280, 2022, "NXB Lao động", new Guid("44444444-4444-4444-4444-444444444403"), "Kinh tế vĩ mô" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222209"),
                columns: new[] { "Author", "Category", "Description", "Isbn", "PageCount", "PublishYear", "Publisher", "Title" },
                values: new object[] { "Bùi Văn Hải", "Khoa học xã hội", "Tiến trình lịch sử Việt Nam từ thời dựng nước đến hiện đại, gắn với truyền thống yêu nước.", "9786040000009", 520, 2017, "NXB Chính trị quốc gia", "Lịch sử Việt Nam" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222210"),
                columns: new[] { "Author", "Category", "CoverTheme", "Description", "Isbn", "PageCount", "PublishYear", "Publisher", "ShelfId", "Title" },
                values: new object[] { "Phan Thị Lan", "Ngoại ngữ", "network", "Mẫu câu giao tiếp theo tình huống, luyện nghe – nói và từ vựng thông dụng.", "9786040000010", 240, 2023, "NXB Đại học Quốc gia", new Guid("44444444-4444-4444-4444-444444444403"), "Tiếng Anh giao tiếp" });
        }
    }
}
