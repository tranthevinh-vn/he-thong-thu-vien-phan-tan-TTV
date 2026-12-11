using Library.Contracts.Enums;
using Library.Data.Entities;

namespace Library.Data;

public static class SeedData
{
    public static readonly DateTime SeedTimestamp = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static readonly User[] Users =
    {
        new() { Id = new Guid("11111111-1111-1111-1111-111111111101"), Name = "Nguyễn Văn An", Email = "an@example.com", Role = "Reader", IsActive = true, CreatedAt = SeedTimestamp },
        new() { Id = new Guid("11111111-1111-1111-1111-111111111102"), Name = "Trần Thị Bình", Email = "binh@example.com", Role = "Reader", IsActive = true, CreatedAt = SeedTimestamp },
        new() { Id = new Guid("11111111-1111-1111-1111-111111111103"), Name = "Lê Văn Cường", Email = "cuong@example.com", Role = "Reader", IsActive = true, CreatedAt = SeedTimestamp },
        new() { Id = new Guid("11111111-1111-1111-1111-111111111104"), Name = "Quản trị viên", Email = "admin@example.com", Role = "Librarian", IsActive = true, CreatedAt = SeedTimestamp }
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

    public static readonly Book[] Books =
    {
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222201"),
            Title = "Lập trình C# căn bản",
            Author = "Phạm Hữu Khang",
            Isbn = "9786040000001",
            Category = "Công nghệ thông tin",
            Description = "Giáo trình nhập môn lập trình C#: cú pháp, kiểu dữ liệu, hướng đối tượng và bài tập thực hành trên .NET.",
            CoverTheme = "tech",
            Publisher = "NXB Bách khoa Hà Nội",
            PublishYear = 2022,
            PageCount = 420,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444405")
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222202"),
            Title = "Kiến trúc phần mềm phân tán",
            Author = "Nguyễn Văn An",
            Isbn = "9786040000002",
            Category = "Công nghệ thông tin",
            Description = "Các mô hình kiến trúc phân tán, giao tiếp bất đồng bộ, nhất quán dữ liệu và thiết kế hệ thống chịu lỗi.",
            CoverTheme = "architecture",
            Publisher = "NXB Khoa học và Kỹ thuật",
            PublishYear = 2023,
            PageCount = 380,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444405")
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222203"),
            Title = "Cơ sở dữ liệu",
            Author = "Trần Thị Bình",
            Isbn = "9786040000003",
            Category = "Công nghệ thông tin",
            Description = "Mô hình quan hệ, chuẩn hóa, ngôn ngữ SQL và thiết kế cơ sở dữ liệu cho ứng dụng thực tế.",
            CoverTheme = "data",
            Publisher = "NXB Giáo dục",
            PublishYear = 2021,
            PageCount = 350,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444405")
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222204"),
            Title = "Mạng máy tính",
            Author = "Lê Văn Cường",
            Isbn = "9786040000004",
            Category = "Công nghệ thông tin",
            Description = "Nguyên lý mạng, mô hình TCP/IP, định tuyến, bảo mật và các giao thức phổ biến.",
            CoverTheme = "network",
            Publisher = "NXB Thông tin và Truyền thông",
            PublishYear = 2020,
            PageCount = 400,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444405")
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222205"),
            Title = "Trí tuệ nhân tạo",
            Author = "Đỗ Minh Dũng",
            Isbn = "9786040000005",
            Category = "Công nghệ thông tin",
            Description = "Tổng quan trí tuệ nhân tạo, học máy, mạng nơ-ron và ứng dụng trong thực tiễn.",
            CoverTheme = "ai",
            Publisher = "NXB Khoa học và Kỹ thuật",
            PublishYear = 2024,
            PageCount = 460,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444405")
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222206"),
            Title = "Toán rời rạc",
            Author = "Vũ Thị Em",
            Isbn = "9786040000006",
            Category = "Toán học",
            Description = "Logic, tập hợp, quan hệ, đồ thị và tổ hợp – nền tảng toán học cho khoa học máy tính.",
            CoverTheme = "math",
            Publisher = "NXB Giáo dục",
            PublishYear = 2019,
            PageCount = 300,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444402")
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222207"),
            Title = "Vật lý đại cương",
            Author = "Hoàng Văn Phúc",
            Isbn = "9786040000007",
            Category = "Khoa học tự nhiên",
            Description = "Cơ học, nhiệt học, điện từ và quang học với ví dụ minh họa sinh động.",
            CoverTheme = "science",
            Publisher = "NXB Giáo dục",
            PublishYear = 2018,
            PageCount = 320,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444402")
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222208"),
            Title = "Kinh tế vĩ mô",
            Author = "Ngô Thị Giang",
            Isbn = "9786040000008",
            Category = "Kinh tế",
            Description = "Các khái niệm kinh tế vĩ mô, chính sách tài khóa, tiền tệ và mô hình tăng trưởng.",
            CoverTheme = "economy",
            Publisher = "NXB Lao động",
            PublishYear = 2022,
            PageCount = 280,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444403")
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222209"),
            Title = "Lịch sử Việt Nam",
            Author = "Bùi Văn Hải",
            Isbn = "9786040000009",
            Category = "Khoa học xã hội",
            Description = "Tiến trình lịch sử Việt Nam từ thời dựng nước đến hiện đại, gắn với truyền thống yêu nước.",
            CoverTheme = "architecture",
            Publisher = "NXB Chính trị quốc gia",
            PublishYear = 2017,
            PageCount = 520,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444404")
        },
        new()
        {
            Id = new Guid("22222222-2222-2222-2222-222222222210"),
            Title = "Tiếng Anh giao tiếp",
            Author = "Phan Thị Lan",
            Isbn = "9786040000010",
            Category = "Ngoại ngữ",
            Description = "Mẫu câu giao tiếp theo tình huống, luyện nghe – nói và từ vựng thông dụng.",
            CoverTheme = "network",
            Publisher = "NXB Đại học Quốc gia",
            PublishYear = 2023,
            PageCount = 240,
            ShelfId = new Guid("44444444-4444-4444-4444-444444444403")
        }
    };

    public static readonly BookCopy[] BookCopies = BuildCopies();

    private static BookCopy[] BuildCopies()
    {
        var copies = new List<BookCopy>();
        var index = 1;
        foreach (var book in Books)
        {
            var count = book.Id.ToString().EndsWith("01") || book.Id.ToString().EndsWith("03") || book.Id.ToString().EndsWith("10")
                ? 3
                : book.Id.ToString().EndsWith("04") || book.Id.ToString().EndsWith("07") || book.Id.ToString().EndsWith("09")
                    ? 1
                    : 2;

            for (var i = 0; i < count; i++)
            {
                copies.Add(new BookCopy
                {
                    Id = new Guid($"33333333-3333-3333-3333-3333333333{index:00}"),
                    BookId = book.Id,
                    Status = BookCopyStatus.Available
                });
                index++;
            }
        }

        return copies.ToArray();
    }
}
