namespace Library.Client.Web.Services;

using Library.Client.Web.Models;

/// <summary>
/// Dữ liệu mẫu (mock) tiếng Việt cho trang chủ. Dùng Id trùng với dữ liệu seed
/// của sách để nút "Đăng ký mượn" vẫn điều hướng được tới trang chi tiết thật.
/// </summary>
public static class MockLibraryData
{
    public static HomeLandingViewModel Build()
    {
        var today = DateTime.Today;

        var featured = new List<BookCardViewModel>
        {
            new()
            {
                Id = "22222222-2222-2222-2222-222222222201",
                Title = "Lập trình C# căn bản",
                Author = "Phạm Hữu Khang",
                CoverImage = "tech",
                Category = "Công nghệ thông tin",
                ShelfLocation = "Kệ A1 - Tầng 1",
                TotalCopies = 3,
                AvailableCopies = 3,
                BorrowCount = 152
            },
            new()
            {
                Id = "22222222-2222-2222-2222-222222222202",
                Title = "Kiến trúc phần mềm phân tán",
                Author = "Nguyễn Văn An",
                CoverImage = "architecture",
                Category = "Công nghệ thông tin",
                ShelfLocation = "Kệ A2 - Tầng 1",
                TotalCopies = 2,
                AvailableCopies = 0,
                BorrowCount = 138,
                ExpectedReturnDate = today.AddDays(5)
            },
            new()
            {
                Id = "22222222-2222-2222-2222-222222222203",
                Title = "Cơ sở dữ liệu",
                Author = "Trần Thị Bình",
                CoverImage = "data",
                Category = "Công nghệ thông tin",
                ShelfLocation = "Kệ A2 - Tầng 1",
                TotalCopies = 3,
                AvailableCopies = 1,
                BorrowCount = 96
            },
            new()
            {
                Id = "22222222-2222-2222-2222-222222222204",
                Title = "Mạng máy tính",
                Author = "Lê Văn Cường",
                CoverImage = "network",
                Category = "Công nghệ thông tin",
                ShelfLocation = "Kệ A3 - Tầng 1",
                TotalCopies = 1,
                AvailableCopies = 0,
                BorrowCount = 74,
                ExpectedReturnDate = today.AddDays(3)
            },
            new()
            {
                Id = "22222222-2222-2222-2222-222222222205",
                Title = "Trí tuệ nhân tạo",
                Author = "Đỗ Minh Dũng",
                CoverImage = "ai",
                Category = "Công nghệ thông tin",
                ShelfLocation = "Kệ B1 - Tầng 2",
                TotalCopies = 2,
                AvailableCopies = 2,
                BorrowCount = 121
            },
            new()
            {
                Id = "22222222-2222-2222-2222-222222222206",
                Title = "Toán rời rạc",
                Author = "Vũ Thị Em",
                CoverImage = "math",
                Category = "Toán học",
                ShelfLocation = "Kệ C1 - Tầng 2",
                TotalCopies = 2,
                AvailableCopies = 2,
                BorrowCount = 45
            },
            new()
            {
                Id = "22222222-2222-2222-2222-222222222207",
                Title = "Vật lý đại cương",
                Author = "Hoàng Văn Phúc",
                CoverImage = "science",
                Category = "Khoa học tự nhiên",
                ShelfLocation = "Kệ C2 - Tầng 2",
                TotalCopies = 1,
                AvailableCopies = 0,
                BorrowCount = 63,
                ExpectedReturnDate = today.AddDays(7)
            },
            new()
            {
                Id = "22222222-2222-2222-2222-222222222208",
                Title = "Kinh tế vĩ mô",
                Author = "Ngô Thị Giang",
                CoverImage = "economy",
                Category = "Kinh tế",
                ShelfLocation = "Kệ D1 - Tầng 3",
                TotalCopies = 2,
                AvailableCopies = 1,
                BorrowCount = 88
            }
        };

        var shelves = new List<ThematicShelfViewModel>
        {
            new()
            {
                Id = "van-hoc-viet-nam",
                Name = "Văn học Việt Nam",
                AreaCode = "Khu A - Kệ 01 đến 05",
                Description = "Tuyển tập truyện ngắn, tiểu thuyết và thơ ca của các tác giả Việt Nam qua nhiều thế hệ. Không gian lý tưởng để bạn đọc khám phá vẻ đẹp tiếng Việt và chiều sâu tâm hồn dân tộc.",
                Animal = "deer"
            },
            new()
            {
                Id = "khoa-hoc-tu-nhien",
                Name = "Khoa học tự nhiên",
                AreaCode = "Khu C - Kệ 01 đến 06",
                Description = "Sách vật lý, hóa học, sinh học và thiên văn giúp bạn hiểu rõ hơn về thế giới tự nhiên. Nhiều tựa sách minh hoạ trực quan, phù hợp cho cả học tập và tò mò khám phá.",
                Animal = "cat"
            },
            new()
            {
                Id = "ky-nang-song",
                Name = "Kỹ năng sống",
                AreaCode = "Khu B - Kệ 03 đến 07",
                Description = "Cẩm nang phát triển bản thân, quản lý thời gian, giao tiếp và tư duy tích cực. Những cuốn sách nhỏ giúp bạn xây dựng thói quen tốt mỗi ngày.",
                Animal = "fox",
                IsRestocking = true
            },
            new()
            {
                Id = "tu-sach-bac-ho",
                Name = "Tủ sách Bác Hồ",
                AreaCode = "Khu A - Kệ 08 đến 10",
                Description = "Tập hợp các tác phẩm, hồi ký và tư liệu về Chủ tịch Hồ Chí Minh. Góc đọc ý nghĩa để tìm hiểu tư tưởng, đạo đức và phong cách của Người.",
                Animal = "dolphin"
            },
            new()
            {
                Id = "stem-sang-tao",
                Name = "STEM & Sáng tạo",
                AreaCode = "Khu D - Kệ 01 đến 04",
                Description = "Sách khoa học, công nghệ, kỹ thuật và toán học gắn với hoạt động thực hành, sáng tạo. Khơi gợi đam mê nghiên cứu và tư duy giải quyết vấn đề.",
                Animal = "bear"
            },
            new()
            {
                Id = "nghe-thuat",
                Name = "Nghệ thuật",
                AreaCode = "Khu E - Kệ 01 đến 03",
                Description = "Sách hội họa, âm nhạc, nhiếp ảnh và mỹ thuật ứng dụng. Một góc nhỏ dành cho những tâm hồn yêu cái đẹp và sáng tạo.",
                Animal = "lizard",
                IsRestocking = true
            },
            new()
            {
                Id = "danh-nhan-the-gioi",
                Name = "Danh nhân thế giới",
                AreaCode = "Khu B - Kệ 08 đến 12",
                Description = "Tiểu sử và câu chuyện về những con người làm thay đổi thế giới ở nhiều lĩnh vực. Nguồn cảm hứng cho bạn trên hành trình học tập và cống hiến.",
                Animal = "mouse"
            }
        };

        var workflowVideos = new List<VideoGuideViewModel>
        {
            new() { Id = "wf-1", Tab = "workflow", Thumbnail = "green", Duration = "04:12", Title = "Hướng dẫn: Cách tra cứu mã kệ và đặt giữ sách trước" },
            new() { Id = "wf-2", Tab = "workflow", Thumbnail = "teal", Duration = "03:05", Title = "Hướng dẫn: Quy trình mượn sách tại quầy trong 3 bước" },
            new() { Id = "wf-3", Tab = "workflow", Thumbnail = "blue", Duration = "02:48", Title = "Hướng dẫn: Gia hạn sách trực tuyến khi gần đến hạn" },
            new() { Id = "wf-4", Tab = "workflow", Thumbnail = "amber", Duration = "03:30", Title = "Hướng dẫn: Trả sách đúng hạn và tránh phí quá hạn" },
            new() { Id = "wf-5", Tab = "workflow", Thumbnail = "olive", Duration = "05:20", Title = "Hướng dẫn: Sử dụng thẻ bạn đọc và tra cứu lịch sử mượn" },
            new() { Id = "wf-6", Tab = "workflow", Thumbnail = "purple", Duration = "04:02", Title = "Hướng dẫn: Đăng ký thẻ bạn đọc cho sinh viên mới" }
        };

        var reviewVideos = new List<VideoGuideViewModel>
        {
            new() { Id = "rv-1", Tab = "review", Thumbnail = "indigo", Duration = "06:15", Title = "Giới thiệu sách: Kiến trúc phần mềm phân tán" },
            new() { Id = "rv-2", Tab = "review", Thumbnail = "rose", Duration = "05:10", Title = "Giới thiệu sách: Lập trình C# căn bản cho người mới" },
            new() { Id = "rv-3", Tab = "review", Thumbnail = "cyan", Duration = "07:00", Title = "Review sách: Trí tuệ nhân tạo và tương lai" },
            new() { Id = "rv-4", Tab = "review", Thumbnail = "lime", Duration = "04:45", Title = "Giới thiệu sách: Toán rời rạc qua ví dụ thực tế" },
            new() { Id = "rv-5", Tab = "review", Thumbnail = "orange", Duration = "08:30", Title = "Sự kiện: Tuần lễ Mượn sách và Sách mới nhập kho" },
            new() { Id = "rv-6", Tab = "review", Thumbnail = "violet", Duration = "05:55", Title = "Giao lưu: Góc bạn đọc chia sẻ cuốn sách tâm đắc" }
        };

        return new HomeLandingViewModel
        {
            FeaturedBooks = featured,
            Shelves = shelves,
            WorkflowVideos = workflowVideos,
            ReviewVideos = reviewVideos
        };
    }
}
