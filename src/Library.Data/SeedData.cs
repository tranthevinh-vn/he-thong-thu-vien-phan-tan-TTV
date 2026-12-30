using Library.Contracts.Enums;
using Library.Data.Entities;

namespace Library.Data;

public static class SeedData
{
    public static readonly DateTime SeedTimestamp = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
    public const string DemoPassword = "ThuVien@123";
    public const string DemoPasswordHash = "AQAAAAIAAYagAAAAEIn8yBMrnqmhz2545bz6WaEFfxRUtwi0+zIxGRE8Pl/ThndN5owNe21KuzXqkARNgw==";

    public static readonly Guid CenterBranchId = new("55555555-5555-5555-5555-555555555501");
    public static readonly Guid Branch2Id = new("55555555-5555-5555-5555-555555555502");
    public static readonly Guid Branch3Id = new("55555555-5555-5555-5555-555555555503");

    public static readonly Branch[] Branches =
    {
        new() { Id = CenterBranchId, Code = "TT", Name = "Chi nhánh Trung tâm", Address = "Số 1 Đại Cồ Việt, Hà Nội", Phone = "024 3869 1234", IsActive = true, CreatedAt = SeedTimestamp },
        new() { Id = Branch2Id, Code = "CS2", Name = "Chi nhánh Cơ sở 2", Address = "Số 2 Phố Huế, Hà Nội", Phone = "024 3869 5678", IsActive = true, CreatedAt = SeedTimestamp },
        new() { Id = Branch3Id, Code = "CS3", Name = "Chi nhánh Cơ sở 3", Address = "Số 3 Nguyễn Trãi, Hà Nội", Phone = "024 3869 9012", IsActive = true, CreatedAt = SeedTimestamp }
    };

    public static readonly User[] Users =
    {
        new() { Id = new Guid("11111111-1111-1111-1111-111111111101"), Name = "Nguyễn Văn An", Email = "an@example.com", Role = "Reader", IsActive = true, PasswordHash = DemoPasswordHash, CreatedAt = SeedTimestamp },
        new() { Id = new Guid("11111111-1111-1111-1111-111111111102"), Name = "Trần Thị Bình", Email = "binh@example.com", Role = "Reader", IsActive = true, PasswordHash = DemoPasswordHash, CreatedAt = SeedTimestamp },
        new() { Id = new Guid("11111111-1111-1111-1111-111111111103"), Name = "Lê Văn Cường", Email = "cuong@example.com", Role = "Reader", IsActive = true, PasswordHash = DemoPasswordHash, CreatedAt = SeedTimestamp },
        new() { Id = new Guid("11111111-1111-1111-1111-111111111104"), Name = "Quản trị viên", Email = "admin@example.com", Role = "Librarian", IsActive = true, PasswordHash = DemoPasswordHash, CreatedAt = SeedTimestamp }
    };

    public static readonly Shelf[] Shelves =
    {
        new() { Id = new Guid("44444444-4444-4444-4444-444444444401"), Name = "Văn học Việt Nam", AreaCode = "Khu A – Kệ VH01", Animal = "deer", Description = "Tác phẩm văn học, truyện ngắn, thơ ca Việt Nam.", IsRestocking = false },
        new() { Id = new Guid("44444444-4444-4444-4444-444444444402"), Name = "Khoa học tự nhiên", AreaCode = "Khu B – Kệ KH02", Animal = "cat", Description = "Toán, lý, hóa, sinh và sách tham khảo khoa học.", IsRestocking = false },
        new() { Id = new Guid("44444444-4444-4444-4444-444444444403"), Name = "Kỹ năng sống", AreaCode = "Khu A – Kệ KN03", Animal = "fox", Description = "Phát triển bản thân, giao tiếp, tài chính cá nhân.", IsRestocking = true },
        new() { Id = new Guid("44444444-4444-4444-4444-444444444404"), Name = "Tủ sách Bác Hồ", AreaCode = "Khu C – Kệ BH04", Animal = "dolphin", Description = "Sách về Chủ tịch Hồ Chí Minh, lịch sử và truyền thống cách mạng.", IsRestocking = false },
        new() { Id = new Guid("44444444-4444-4444-4444-444444444405"), Name = "STEM & Sáng tạo", AreaCode = "Khu B – Kệ ST05", Animal = "bear", Description = "Công nghệ, kỹ thuật, tin học và các dự án sáng tạo.", IsRestocking = false },
        new() { Id = new Guid("44444444-4444-4444-4444-444444444406"), Name = "Nghệ thuật", AreaCode = "Khu C – Kệ NT06", Animal = "lizard", Description = "Hội họa, âm nhạc, thiết kế và mỹ thuật ứng dụng.", IsRestocking = true },
        new() { Id = new Guid("44444444-4444-4444-4444-444444444407"), Name = "Danh nhân thế giới", AreaCode = "Khu A – Kệ DN07", Animal = "mouse", Description = "Tiểu sử, câu chuyện về các danh nhân và nhà khoa học.", IsRestocking = false }
    };

    private static readonly Book[] CuratedBooks =
    {
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222201"),
            Title = "Chí Phèo",
            Author = "Nam Cao",
            Isbn = "9786049761249",
            Category = "Văn học",
            Description = "Tập truyện ngắn tiêu biểu của Nam Cao về người nông dân bị tha hóa trong xã hội cũ, nổi bật với bi kịch Chí Phèo và khát vọng làm người lương thiện.",
            CoverTheme = "architecture",
            Publisher = "NXB Văn học",
            PublishYear = 2019,
            PageCount = 326,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444401"),
            CoverImageUrl = "/images/covers/chi-pheo.jpg",
            PreviewPdfUrl = "/previews/chi-pheo.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222202"),
            Title = "Dế Mèn phiêu lưu ký",
            Author = "Tô Hoài",
            Isbn = "9786042030540",
            Category = "Văn học",
            Description = "Truyện đồng thoại kinh điển của Tô Hoài kể về hành trình phiêu lưu của Dế Mèn qua thế giới loài vật, gửi gắm bài học về lòng nhân ái và lý tưởng sống.",
            CoverTheme = "economy",
            Publisher = "NXB Kim Đồng",
            PublishYear = 2019,
            PageCount = 192,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444401"),
            CoverImageUrl = "/images/covers/de-men-phieu-luu-ky.jpg",
            PreviewPdfUrl = "/previews/de-men-phieu-luu-ky.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222203"),
            Title = "Truyện Kiều (The Tale of Kiều)",
            Author = "Nguyễn Du",
            Isbn = "9780394483993",
            Category = "Văn học",
            Description = "Kiệt tác thơ Nôm của Nguyễn Du xoay quanh cuộc đời Thúy Kiều, phản ánh thân phận con người và khát vọng công lý, tình yêu, tự do.",
            CoverTheme = "architecture",
            Publisher = "Vintage Books",
            PublishYear = 1973,
            PageCount = 166,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444401"),
            CoverImageUrl = "/images/covers/truyen-kieu.jpg",
            PreviewPdfUrl = "/previews/truyen-kieu.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222204"),
            Title = "Tôi thấy hoa vàng trên cỏ xanh",
            Author = "Nguyễn Nhật Ánh",
            Isbn = "9786041158023",
            Category = "Văn học",
            Description = "Tiểu thuyết tuổi thơ của Nguyễn Nhật Ánh về làng quê nghèo, tình anh em và những rung động đầu đời trong trẻo.",
            CoverTheme = "economy",
            Publisher = "NXB Trẻ",
            PublishYear = 2018,
            PageCount = 376,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444401"),
            CoverImageUrl = "/images/covers/toi-thay-hoa-vang-tren-co-xanh.jpg",
            PreviewPdfUrl = "/previews/toi-thay-hoa-vang-tren-co-xanh.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222205"),
            Title = "Mắt biếc",
            Author = "Nguyễn Nhật Ánh",
            Isbn = "9786041005143",
            Category = "Văn học",
            Description = "Tiểu thuyết Nguyễn Nhật Ánh về mối tình đơn phương của Ngạn dành cho Hà Lan, gắn với một làng quê và tuổi trẻ nhiều tiếc nuối.",
            CoverTheme = "architecture",
            Publisher = "NXB Trẻ",
            PublishYear = 2013,
            PageCount = 234,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444401"),
            CoverImageUrl = "/images/covers/mat-biec.jpg",
            PreviewPdfUrl = "/previews/mat-biec.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222206"),
            Title = "Cho tôi xin một vé đi tuổi thơ (Ticket to Childhood)",
            Author = "Nguyễn Nhật Ánh",
            Isbn = "9780715649824",
            Category = "Văn học",
            Description = "Tác phẩm Nguyễn Nhật Ánh kể về nhóm bạn nhỏ mong lớn lên, rồi khi lớn lại muốn trở về tuổi thơ hồn nhiên.",
            CoverTheme = "economy",
            Publisher = "Gerald Duckworth & Co Ltd",
            PublishYear = 2001,
            PageCount = null,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444401"),
            CoverImageUrl = "/images/covers/cho-toi-xin-mot-ve-di-tuoi-tho.jpg",
            PreviewPdfUrl = "/previews/cho-toi-xin-mot-ve-di-tuoi-tho.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222207"),
            Title = "Ho Chi Minh: A Life",
            Author = "William J. Duiker",
            Isbn = "9780786887019",
            Category = "Lịch sử",
            Description = "Tiểu sử của William J. Duiker về Chủ tịch Hồ Chí Minh, dựa trên nhiều nguồn tư liệu quốc tế, từ tuổi thơ đến vai trò lãnh đạo cách mạng Việt Nam.",
            CoverTheme = "architecture",
            Publisher = "Hyperion",
            PublishYear = 2000,
            PageCount = 695,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444404"),
            CoverImageUrl = "/images/covers/ho-chi-minh-a-life.jpg",
            PreviewPdfUrl = "/previews/ho-chi-minh-a-life.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222208"),
            Title = "Ho Chi Minh: A Biography",
            Author = "Pierre Brocheux",
            Isbn = "9780521850629",
            Category = "Lịch sử",
            Description = "Nghiên cứu tiểu sử của Pierre Brocheux, khắc họa Hồ Chí Minh trong bối cảnh lịch sử Việt Nam và phong trào cộng sản quốc tế thế kỷ XX.",
            CoverTheme = "economy",
            Publisher = "Cambridge University Press",
            PublishYear = 2007,
            PageCount = 288,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444404"),
            CoverImageUrl = "/images/covers/ho-chi-minh-a-biography.jpg",
            PreviewPdfUrl = "/previews/ho-chi-minh-a-biography.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222209"),
            Title = "Nhật ký trong tù (Prison Diary)",
            Author = "Hồ Chí Minh",
            Isbn = "9780552671651",
            Category = "Lịch sử",
            Description = "Tập thơ Nhật ký trong tù của Hồ Chí Minh, được sáng tác trong thời gian bị giam giữ tại Trung Quốc, thể hiện tinh thần kiên cường và tình yêu thiên nhiên.",
            CoverTheme = "architecture",
            Publisher = "Bantam",
            PublishYear = 1971,
            PageCount = 103,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444404"),
            CoverImageUrl = "/images/covers/prison-diary.jpg",
            PreviewPdfUrl = "/previews/prison-diary.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222210"),
            Title = "Ho Chi Minh: The Missing Years",
            Author = "Sophie Quinn-Judge",
            Isbn = "9781850656586",
            Category = "Lịch sử",
            Description = "Công trình của Sophie Quinn-Judge tập trung vào giai đoạn 1919–1941, góp phần làm rõ những năm ít được biết đến trong cuộc đời Hồ Chí Minh.",
            CoverTheme = "economy",
            Publisher = "C. Hurst & Co.",
            PublishYear = 2003,
            PageCount = 356,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444404"),
            CoverImageUrl = "/images/covers/ho-chi-minh-missing-years.jpg",
            PreviewPdfUrl = "/previews/ho-chi-minh-missing-years.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222211"),
            Title = "Lược sử thời gian (A Brief History of Time)",
            Author = "Stephen Hawking",
            Isbn = "9780553173253",
            Category = "Khoa học tự nhiên",
            Description = "Tác phẩm phổ biến khoa học của Stephen Hawking về vũ trụ học, hố đen, thời gian và nguồn gốc vũ trụ.",
            CoverTheme = "science",
            Publisher = "Bantam Books",
            PublishYear = 1988,
            PageCount = 198,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444402"),
            CoverImageUrl = "/images/covers/a-brief-history-of-time.jpg",
            PreviewPdfUrl = "/previews/a-brief-history-of-time.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222212"),
            Title = "Nguồn gốc các loài (On the Origin of Species)",
            Author = "Charles Darwin",
            Isbn = "9780486450063",
            Category = "Khoa học tự nhiên",
            Description = "Tác phẩm nền tảng của Charles Darwin trình bày thuyết chọn lọc tự nhiên và cách các loài tiến hóa qua thời gian.",
            CoverTheme = "science",
            Publisher = "Dover Publications",
            PublishYear = 2006,
            PageCount = 384,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444402"),
            CoverImageUrl = "/images/covers/on-the-origin-of-species.jpg",
            PreviewPdfUrl = "/previews/on-the-origin-of-species.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222213"),
            Title = "Lược sử vạn vật (A Short History of Nearly Everything)",
            Author = "Bill Bryson",
            Isbn = "9780767908184",
            Category = "Khoa học tự nhiên",
            Description = "Bill Bryson dẫn người đọc qua những câu hỏi lớn của khoa học, từ Vụ nổ lớn đến sự sống, bằng lối kể chuyện dí dỏm, dễ hiểu.",
            CoverTheme = "science",
            Publisher = "Broadway Books",
            PublishYear = 2003,
            PageCount = 544,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444402"),
            CoverImageUrl = "/images/covers/a-short-history-of-nearly-everything.jpg",
            PreviewPdfUrl = "/previews/a-short-history-of-nearly-everything.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222214"),
            Title = "Vũ trụ (Cosmos)",
            Author = "Carl Sagan",
            Isbn = "9780394502946",
            Category = "Khoa học tự nhiên",
            Description = "Cuốn sách của Carl Sagan đưa độc giả khám phá vũ trụ, sự sống và vị trí của con người trong dòng chảy tiến hóa tri thức.",
            CoverTheme = "science",
            Publisher = "Random House",
            PublishYear = 1980,
            PageCount = 365,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444402"),
            CoverImageUrl = "/images/covers/cosmos.jpg",
            PreviewPdfUrl = "/previews/cosmos.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222215"),
            Title = "Đắc nhân tâm (How to Win Friends and Influence People)",
            Author = "Dale Carnegie",
            Isbn = "9780762462018",
            Category = "Kỹ năng sống",
            Description = "Sách kỹ năng kinh điển của Dale Carnegie về giao tiếp, ứng xử, xây dựng quan hệ và ảnh hưởng tích cực đến người khác.",
            CoverTheme = "economy",
            Publisher = "Simon & Schuster",
            PublishYear = 1936,
            PageCount = 288,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444403"),
            CoverImageUrl = "/images/covers/how-to-win-friends.jpg",
            PreviewPdfUrl = "/previews/how-to-win-friends.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222216"),
            Title = "7 thói quen của bạn trẻ thành đạt (The 7 Habits of Highly Effective Teens)",
            Author = "Sean Covey",
            Isbn = "9780684856094",
            Category = "Kỹ năng sống",
            Description = "Sean Covey chuyển hóa 7 thói quen thành đạt thành lời khuyên gần gũi cho tuổi teen về học tập, quan hệ và định hướng tương lai.",
            CoverTheme = "economy",
            Publisher = "Simon & Schuster",
            PublishYear = 1998,
            PageCount = 268,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444403"),
            CoverImageUrl = "/images/covers/7-habits-teens.jpg",
            PreviewPdfUrl = "/previews/7-habits-teens.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222217"),
            Title = "Cha giàu cha nghèo (Rich Dad Poor Dad)",
            Author = "Robert T. Kiyosaki",
            Isbn = "9781612680194",
            Category = "Kỹ năng sống",
            Description = "Robert Kiyosaki kể câu chuyện hai người cha với hai cách nhìn về tiền bạc, nhấn mạnh giáo dục tài chính và tư duy đầu tư.",
            CoverTheme = "economy",
            Publisher = "Plata Publishing",
            PublishYear = 2017,
            PageCount = 336,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444403"),
            CoverImageUrl = "/images/covers/rich-dad-poor-dad.jpg",
            PreviewPdfUrl = "/previews/rich-dad-poor-dad.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222218"),
            Title = "Thay đổi tí hon, hiệu quả bất ngờ (Atomic Habits)",
            Author = "James Clear",
            Isbn = "9780735211292",
            Category = "Kỹ năng sống",
            Description = "James Clear trình bày phương pháp xây dựng thói quen tốt và loại bỏ thói quen xấu bằng những thay đổi nhỏ, có hệ thống.",
            CoverTheme = "economy",
            Publisher = "Avery",
            PublishYear = 2018,
            PageCount = 320,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444403"),
            CoverImageUrl = "/images/covers/atomic-habits.jpg",
            PreviewPdfUrl = "/previews/atomic-habits.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222219"),
            Title = "Clean Code – Mã sạch và nghệ thuật phát triển phần mềm",
            Author = "Robert C. Martin",
            Isbn = "9780132350884",
            Category = "Công nghệ thông tin",
            Description = "Robert C. Martin chia sẻ nguyên tắc viết mã nguồn dễ đọc, dễ bảo trì, kèm nhiều ví dụ refactoring thực tế.",
            CoverTheme = "tech",
            Publisher = "Prentice Hall",
            PublishYear = 2008,
            PageCount = 464,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444405"),
            CoverImageUrl = "/images/covers/clean-code.jpg",
            PreviewPdfUrl = "/previews/clean-code.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222220"),
            Title = "Lập trình viên chuyên nghiệp (The Pragmatic Programmer)",
            Author = "Andrew Hunt; David Thomas",
            Isbn = "9780135957059",
            Category = "Công nghệ thông tin",
            Description = "Andrew Hunt và David Thomas đúc kết thói quen, nguyên lý và công cụ giúp lập trình viên làm việc chuyên nghiệp, thích ứng nhanh.",
            CoverTheme = "architecture",
            Publisher = "Addison-Wesley",
            PublishYear = 2019,
            PageCount = 352,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444405"),
            CoverImageUrl = "/images/covers/the-pragmatic-programmer.jpg",
            PreviewPdfUrl = "/previews/the-pragmatic-programmer.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222221"),
            Title = "Design Patterns – Những mẫu thiết kế hướng đối tượng",
            Author = "Erich Gamma; Richard Helm; Ralph Johnson; John Vlissides",
            Isbn = "9780201633610",
            Category = "Công nghệ thông tin",
            Description = "Nhóm GoF giới thiệu 23 mẫu thiết kế hướng đối tượng kinh điển, cách áp dụng và đánh đổi khi xây dựng phần mềm.",
            CoverTheme = "data",
            Publisher = "Addison-Wesley",
            PublishYear = 1994,
            PageCount = 395,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444405"),
            CoverImageUrl = "/images/covers/design-patterns.jpg",
            PreviewPdfUrl = "/previews/design-patterns.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222222"),
            Title = "Cấu trúc dữ liệu và giải thuật (Introduction to Algorithms)",
            Author = "Thomas H. Cormen; Charles E. Leiserson; Ronald L. Rivest; Clifford Stein",
            Isbn = "9780262033848",
            Category = "Công nghệ thông tin",
            Description = "Giáo trình thuật toán toàn diện của CLRS, trình bày nền tảng lý thuyết và nhiều thuật toán quan trọng kèm phân tích độ phức tạp.",
            CoverTheme = "ai",
            Publisher = "MIT Press",
            PublishYear = 2009,
            PageCount = 1312,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444405"),
            CoverImageUrl = "/images/covers/introduction-to-algorithms.jpg",
            PreviewPdfUrl = "/previews/introduction-to-algorithms.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222223"),
            Title = "Dự án Phượng Hoàng (The Phoenix Project)",
            Author = "Gene Kim; Kevin Behr; George Spafford",
            Isbn = "9781942788300",
            Category = "Công nghệ thông tin",
            Description = "Gene Kim và cộng sự kể câu chuyện về một doanh nghiệp đang gặp khủng hoảng IT, qua đó minh họa DevOps, Lean và quản trị luồng công việc.",
            CoverTheme = "network",
            Publisher = "IT Revolution Press",
            PublishYear = 2018,
            PageCount = 432,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444405"),
            CoverImageUrl = "/images/covers/the-phoenix-project.jpg",
            PreviewPdfUrl = "/previews/the-phoenix-project.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222224"),
            Title = "Câu chuyện nghệ thuật (The Story of Art)",
            Author = "E. H. Gombrich",
            Isbn = "9780714832470",
            Category = "Nghệ thuật",
            Description = "Tác phẩm kinh điển của E. H. Gombrich về lịch sử nghệ thuật thế giới, từ tranh hang động đến nghệ thuật hiện đại.",
            CoverTheme = "architecture",
            Publisher = "Phaidon Press",
            PublishYear = 1995,
            PageCount = 688,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444406"),
            CoverImageUrl = "/images/covers/the-story-of-art.jpg",
            PreviewPdfUrl = "/previews/the-story-of-art.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222225"),
            Title = "Màu sắc và ánh sáng (Color and Light)",
            Author = "James Gurney",
            Isbn = "9780740797712",
            Category = "Nghệ thuật",
            Description = "James Gurney hướng dẫn họa sĩ quan sát và sử dụng màu sắc, ánh sáng trong vẽ tranh thực tế và minh họa.",
            CoverTheme = "ai",
            Publisher = "Andrews McMeel Publishing",
            PublishYear = 2010,
            PageCount = 224,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444406"),
            CoverImageUrl = "/images/covers/color-and-light.jpg",
            PreviewPdfUrl = "/previews/color-and-light.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222226"),
            Title = "Cách nhìn sự vật (Ways of Seeing)",
            Author = "John Berger",
            Isbn = "9780140135152",
            Category = "Nghệ thuật",
            Description = "John Berger phân tích cách con người nhìn và cảm nhận hình ảnh, mối quan hệ giữa nghệ thuật, quảng cáo và quyền lực.",
            CoverTheme = "architecture",
            Publisher = "Penguin Books",
            PublishYear = 1990,
            PageCount = 176,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444406"),
            CoverImageUrl = "/images/covers/ways-of-seeing.jpg",
            PreviewPdfUrl = "/previews/ways-of-seeing.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222227"),
            Title = "Steve Jobs",
            Author = "Walter Isaacson",
            Isbn = "9781451648539",
            Category = "Danh nhân",
            Description = "Tiểu sử Steve Jobs của Walter Isaacson dựa trên nhiều cuộc phỏng vấn, tái hiện con người và di sản của nhà đồng sáng lập Apple.",
            CoverTheme = "tech",
            Publisher = "Simon & Schuster",
            PublishYear = 2011,
            PageCount = 656,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444407"),
            CoverImageUrl = "/images/covers/steve-jobs.jpg",
            PreviewPdfUrl = "/previews/steve-jobs.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222228"),
            Title = "Einstein: Cuộc đời và vũ trụ (Einstein: His Life and Universe)",
            Author = "Walter Isaacson",
            Isbn = "9780743264730",
            Category = "Danh nhân",
            Description = "Walter Isaacson kể về cuộc đời Albert Einstein, từ những năm thiên tài vật lý đến vai trò công dân và nhà hoạt động hòa bình.",
            CoverTheme = "science",
            Publisher = "Simon & Schuster",
            PublishYear = 2007,
            PageCount = 675,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444407"),
            CoverImageUrl = "/images/covers/einstein.jpg",
            PreviewPdfUrl = "/previews/einstein.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222229"),
            Title = "Leonardo da Vinci",
            Author = "Walter Isaacson",
            Isbn = "9781501139154",
            Category = "Danh nhân",
            Description = "Tiểu sử của Walter Isaacson về Leonardo da Vinci, người nghệ sĩ – nhà phát minh – nhà khoa học với trí tò mò bất tận.",
            CoverTheme = "architecture",
            Publisher = "Simon & Schuster",
            PublishYear = 2017,
            PageCount = 599,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444407"),
            CoverImageUrl = "/images/covers/leonardo-da-vinci.jpg",
            PreviewPdfUrl = "/previews/leonardo-da-vinci.pdf",
            PreviewPageCount = 5
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222230"),
            Title = "Marie Curie: Một cuộc đời (Marie Curie: A Life)",
            Author = "Susan Quinn",
            Isbn = "9780201887945",
            Category = "Danh nhân",
            Description = "Tiểu sử của Susan Quinn về Marie Curie, nhà khoa học tiên phong với hai giải Nobel và cuộc đời nghiên cứu phóng xạ đầy thử thách.",
            CoverTheme = "science",
            Publisher = "Addison-Wesley",
            PublishYear = 1995,
            PageCount = 509,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444407"),
            CoverImageUrl = "/images/covers/marie-curie.jpg",
            PreviewPdfUrl = "/previews/marie-curie.pdf",
            PreviewPageCount = 5
        }
    };

    public static readonly Book[] Books = BuildBooks();

    private static Book[] BuildBooks()
    {
        var categories = new[]
        {
            "Văn học",
            "Khoa học tự nhiên",
            "Kỹ năng sống",
            "Lịch sử",
            "Công nghệ thông tin",
            "Nghệ thuật",
            "Danh nhân"
        };
        var shelfIds = new[]
        {
            new Guid("44444444-4444-4444-4444-444444444401"),
            new Guid("44444444-4444-4444-4444-444444444402"),
            new Guid("44444444-4444-4444-4444-444444444403"),
            new Guid("44444444-4444-4444-4444-444444444404"),
            new Guid("44444444-4444-4444-4444-444444444405"),
            new Guid("44444444-4444-4444-4444-444444444406"),
            new Guid("44444444-4444-4444-4444-444444444407")
        };
        var themes = new[] { "architecture", "economy", "science", "tech" };
        var extraTitles = new (string Title, string Author, string Publisher, int Year, int Pages, int ShelfIndex)[]
        {
            ("Số đỏ", "Vũ Trọng Phụng", "NXB Văn học", 2018, 320, 0),
            ("Tắt đèn", "Ngô Tất Tố", "NXB Văn học", 2019, 280, 0),
            ("Lão Hạc", "Nam Cao", "NXB Văn học", 2020, 240, 0),
            ("Vợ nhặt", "Kim Lân", "NXB Văn học", 2017, 210, 0),
            ("Truyện ngắn Nguyễn Minh Châu", "Nguyễn Minh Châu", "NXB Giáo dục", 2016, 350, 0),
            ("Người lái đò sông Đà", "Nguyễn Tuân", "NXB Văn học", 2020, 250, 0),
            ("Gió lạnh đầu mùa", "Thạch Lam", "NXB Hội Nhà văn", 2018, 230, 0),
            ("Nỗi buồn chiến tranh", "Bảo Ninh", "NXB Trẻ", 2019, 412, 0),
            ("Hà Nội băm sáu phố phường", "Thạch Lam", "NXB Hội Nhà văn", 2016, 220, 0),
            ("Tùy bút Nguyễn Tuân", "Nguyễn Tuân", "NXB Văn học", 2015, 300, 0),

            ("Vũ trụ trong vỏ hạt dẻ", "Stephen Hawking", "NXB Trẻ", 2019, 320, 1),
            ("Sapiens: Lược sử loài người", "Yuval Noah Harari", "NXB Thế giới", 2020, 560, 1),
            ("Nguồn gốc các loài", "Charles Darwin", "NXB Tri thức", 2018, 520, 1),
            ("Hóa học vui", "Nhiều tác giả", "NXB Giáo dục", 2017, 280, 1),
            ("Vật lý lượng tử cho người bận rộn", "Nhiều tác giả", "NXB Tri thức", 2021, 300, 1),
            ("Thế giới vi mô", "Nhiều tác giả", "NXB Khoa học tự nhiên", 2020, 260, 1),
            ("Toán học và trí tưởng tượng", "Nhiều tác giả", "NXB Giáo dục", 2019, 340, 1),
            ("Địa chất học đại cương", "Nhiều tác giả", "NXB Đại học Quốc gia", 2018, 420, 1),
            ("Sinh thái học và môi trường", "Nhiều tác giả", "NXB Khoa học tự nhiên", 2022, 390, 1),
            ("Thiên văn học quan sát", "Nhiều tác giả", "NXB Tri thức", 2021, 360, 1),

            ("Tư duy nhanh và chậm", "Daniel Kahneman", "NXB Thế giới", 2019, 620, 2),
            ("Sức mạnh của thói quen", "Charles Duhigg", "NXB Lao động", 2018, 450, 2),
            ("Dám bị ghét", "Ichiro Kishimi", "NXB Dân trí", 2020, 360, 2),
            ("Grit: Bền bỉ", "Angela Duckworth", "NXB Lao động", 2021, 420, 2),
            ("Làm việc sâu", "Cal Newport", "NXB Dân trí", 2022, 380, 2),
            ("Nghệ thuật tư duy rành mạch", "Rolf Dobelli", "NXB Thế giới", 2017, 330, 2),
            ("Kỹ năng giao tiếp hiệu quả", "Nhiều tác giả", "NXB Lao động", 2019, 240, 2),
            ("Quản lý thời gian theo phương pháp Pomodoro", "Francesco Cirillo", "NXB Lao động", 2020, 220, 2),
            ("Tài chính cá nhân cho người mới bắt đầu", "Nhiều tác giả", "NXB Tài chính", 2022, 280, 2),
            ("Mindset: Tư duy phát triển", "Carol Dweck", "NXB Dân trí", 2021, 400, 2),

            ("Hồ Chí Minh: Tác phẩm và cuộc đời", "Nhiều tác giả", "NXB Chính trị Quốc gia", 2020, 420, 3),
            ("Lịch sử Việt Nam từ nguồn gốc đến thế kỷ XIX", "Nhiều tác giả", "NXB Giáo dục", 2019, 480, 3),
            ("Việt Nam sử lược", "Trần Trọng Kim", "NXB Văn học", 2018, 520, 3),
            ("Đại Việt sử ký toàn thư (trích)", "Ngô Sĩ Liên", "NXB Khoa học xã hội", 2017, 600, 3),
            ("Chiến thắng Điện Biên Phủ", "Nhiều tác giả", "NXB Chính trị Quốc gia", 2019, 360, 3),
            ("Tuyên ngôn độc lập và giá trị lịch sử", "Nhiều tác giả", "NXB Chính trị Quốc gia", 2020, 300, 3),
            ("Hành trình tìm đường cứu nước của Nguyễn Ái Quốc", "Nhiều tác giả", "NXB Chính trị Quốc gia", 2021, 350, 3),
            ("Lịch sử thế giới cận đại", "Nhiều tác giả", "NXB Giáo dục", 2018, 410, 3),
            ("Văn hóa và lịch sử Việt Nam", "Nhiều tác giả", "NXB Khoa học xã hội", 2019, 390, 3),
            ("Ký ức lịch sử và truyền thống cách mạng", "Nhiều tác giả", "NXB Chính trị Quốc gia", 2021, 280, 3),

            ("Cấu trúc dữ liệu và giải thuật", "Nhiều tác giả", "NXB Giáo dục", 2020, 480, 4),
            ("Lập trình Python cơ bản", "Nhiều tác giả", "NXB Bách Khoa", 2021, 420, 4),
            ("Nhập môn trí tuệ nhân tạo", "Nhiều tác giả", "NXB Bách Khoa", 2022, 520, 4),
            ("Mạng máy tính và Internet", "Nhiều tác giả", "NXB Giáo dục", 2019, 400, 4),
            ("Cơ sở dữ liệu quan hệ", "Nhiều tác giả", "NXB Bách Khoa", 2020, 450, 4),
            ("An toàn thông tin cho người dùng", "Nhiều tác giả", "NXB Thông tin và Truyền thông", 2021, 360, 4),
            ("Thiết kế web hiện đại", "Nhiều tác giả", "NXB Bách Khoa", 2022, 380, 4),
            ("Học máy ứng dụng", "Nhiều tác giả", "NXB Bách Khoa", 2022, 500, 4),
            ("Điện tử cơ bản cho học sinh", "Nhiều tác giả", "NXB Giáo dục", 2018, 300, 4),
            ("Sáng tạo với Arduino và robot", "Nhiều tác giả", "NXB Trẻ", 2021, 340, 4),

            ("Lịch sử nghệ thuật", "Ernst Gombrich", "NXB Tri thức", 2019, 680, 5),
            ("Những nguyên lý thiết kế", "Nhiều tác giả", "NXB Xây dựng", 2020, 320, 5),
            ("Màu sắc và bố cục", "Nhiều tác giả", "NXB Mỹ thuật", 2018, 280, 5),
            ("Âm nhạc cổ điển nhập môn", "Nhiều tác giả", "NXB Âm nhạc", 2019, 340, 5),
            ("Nhiếp ảnh: Ngôn ngữ ánh sáng", "Nhiều tác giả", "NXB Văn hóa", 2021, 300, 5),
            ("Kiến trúc Việt Nam truyền thống", "Nhiều tác giả", "NXB Xây dựng", 2020, 360, 5),
            ("Hội họa Ấn tượng", "Nhiều tác giả", "NXB Mỹ thuật", 2017, 310, 5),
            ("Thiết kế đồ họa thực hành", "Nhiều tác giả", "NXB Văn hóa", 2022, 330, 5),
            ("Điện ảnh: Nghệ thuật kể chuyện", "Nhiều tác giả", "NXB Thế giới", 2021, 400, 5),
            ("Mỹ thuật ứng dụng đương đại", "Nhiều tác giả", "NXB Mỹ thuật", 2022, 290, 5),

            ("Bill Gates: Cuộc đời và sự nghiệp", "Nhiều tác giả", "NXB Thế giới", 2020, 480, 6),
            ("Warren Buffett: Đầu tư và triết lý sống", "Nhiều tác giả", "NXB Tài chính", 2019, 420, 6),
            ("Nelson Mandela: Cuộc đời vĩ đại", "Nhiều tác giả", "NXB Thế giới", 2018, 520, 6),
            ("Marie Curie và khoa học hiện đại", "Nhiều tác giả", "NXB Khoa học", 2019, 360, 6),
            ("Ada Lovelace: Người tiên phong máy tính", "Nhiều tác giả", "NXB Bách Khoa", 2021, 300, 6),
            ("Alan Turing: Trí tuệ và bí ẩn", "Nhiều tác giả", "NXB Thế giới", 2020, 380, 6),
            ("Stephen Hawking: Vũ trụ và cuộc đời", "Nhiều tác giả", "NXB Trẻ", 2021, 350, 6),
            ("Những danh nhân Việt Nam tiêu biểu", "Nhiều tác giả", "NXB Giáo dục", 2020, 320, 6),
            ("Katherine Johnson: Người tính toán của NASA", "Nhiều tác giả", "NXB Thế giới", 2022, 280, 6),
            ("Nikola Tesla: Thiên tài điện học", "Nhiều tác giả", "NXB Khoa học", 2019, 360, 6)
        };

        var books = new List<Book>(CuratedBooks.Length + extraTitles.Length);
        for (var i = 0; i < CuratedBooks.Length; i++)
        {
            var book = CuratedBooks[i];
            book.IsFeatured = false;
            book.CreatedAt = SeedTimestamp.AddDays(i * 3);
            books.Add(book);
        }

        for (var i = 0; i < extraTitles.Length; i++)
        {
            var item = extraTitles[i];
            var shelfIndex = item.ShelfIndex;
            var index = books.Count;
            books.Add(new Book
            {
                Id = new Guid($"22222222-2222-2222-2222-{(231 + i):D12}"),
                Title = item.Title,
                Author = item.Author,
                Isbn = GenerateIsbn13(i),
                Category = categories[shelfIndex],
                Description = $"{item.Title} của {item.Author} là đầu sách tiêu biểu thuộc nhóm {categories[shelfIndex]}, phù hợp cho bạn đọc tham khảo và nghiên cứu.",
                CoverTheme = themes[i % themes.Length],
                CoverImageUrl = null,
                PreviewPdfUrl = null,
                PreviewPageCount = 0,
                Publisher = item.Publisher,
                PublishYear = item.Year,
                PageCount = item.Pages,
                ShelfId = shelfIds[shelfIndex],
                CreatedAt = SeedTimestamp.AddDays(index * 3)
            });
        }

        var featuredIndexes = new HashSet<int> { 0, 4, 9, 14, 19, 24, 32, 42, 53, 65, 78, 90 };
        for (var i = 0; i < books.Count; i++)
        {
            books[i].IsFeatured = featuredIndexes.Contains(i);
        }

        return books.ToArray();
    }

    private static string GenerateIsbn13(int sequence)
    {
        var base12 = $"978604{200000 + sequence:D6}";
        var sum = 0;
        for (var i = 0; i < 12; i++)
        {
            sum += (base12[i] - '0') * (i % 2 == 0 ? 1 : 3);
        }

        var checkDigit = (10 - sum % 10) % 10;
        return base12 + checkDigit;
    }

    public static readonly BookCopy[] BookCopies = BuildCopies();

    private static BookCopy[] BuildCopies()
    {
        var copies = new List<BookCopy>(Books.Length * 3);

        for (var bookIndex = 0; bookIndex < Books.Length; bookIndex++)
        {
            for (var copyIndex = 1; copyIndex <= 3; copyIndex++)
            {
                var branchId = copyIndex switch
                {
                    1 => CenterBranchId,
                    2 => Branch2Id,
                    _ => Branch3Id
                };
                var status = copyIndex switch
                {
                    1 => BookCopyStatus.Available,
                    2 when bookIndex > 0 && bookIndex % 5 == 0 => BookCopyStatus.Borrowed,
                    3 when bookIndex > 0 && bookIndex % 7 == 0 => BookCopyStatus.Reserved,
                    _ => BookCopyStatus.Available
                };
                copies.Add(new BookCopy
                {
                    Id = new Guid($"33333333-3333-3333-3333-{bookIndex + 1:0000}{copyIndex:00000000}"),
                    BookId = Books[bookIndex].Id,
                    BranchId = branchId,
                    Status = status
                });
            }
        }

        return copies.ToArray();
    }
}
