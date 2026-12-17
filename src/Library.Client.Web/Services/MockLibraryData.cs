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
        var featured = new List<BookCardViewModel>
        {
            new()
            {
                Id = "22222222-2222-2222-2222-222222222201",
                Title = "Chí Phèo",
                Author = "Nam Cao",
                CoverImage = "architecture",
                CoverImageUrl = "/images/covers/chi-pheo.jpg",
                Category = "Văn học",
                ShelfLocation = "Văn học Việt Nam",
                TotalCopies = 3,
                AvailableCopies = 3,
                BorrowCount = 0
            },
            new()
            {
                Id = "22222222-2222-2222-2222-222222222202",
                Title = "Dế Mèn phiêu lưu ký",
                Author = "Tô Hoài",
                CoverImage = "economy",
                CoverImageUrl = "/images/covers/de-men-phieu-luu-ky.jpg",
                Category = "Văn học",
                ShelfLocation = "Văn học Việt Nam",
                TotalCopies = 3,
                AvailableCopies = 3,
                BorrowCount = 0
            },
            new()
            {
                Id = "22222222-2222-2222-2222-222222222205",
                Title = "Mắt biếc",
                Author = "Nguyễn Nhật Ánh",
                CoverImage = "architecture",
                CoverImageUrl = "/images/covers/mat-biec.jpg",
                Category = "Văn học",
                ShelfLocation = "Văn học Việt Nam",
                TotalCopies = 3,
                AvailableCopies = 3,
                BorrowCount = 0
            },
            new()
            {
                Id = "22222222-2222-2222-2222-222222222207",
                Title = "Ho Chi Minh: A Life",
                Author = "William J. Duiker",
                CoverImage = "architecture",
                CoverImageUrl = "/images/covers/ho-chi-minh-a-life.jpg",
                Category = "Lịch sử",
                ShelfLocation = "Tủ sách Bác Hồ",
                TotalCopies = 3,
                AvailableCopies = 3,
                BorrowCount = 0
            },
            new()
            {
                Id = "22222222-2222-2222-2222-222222222211",
                Title = "Lược sử thời gian (A Brief History of Time)",
                Author = "Stephen Hawking",
                CoverImage = "science",
                CoverImageUrl = "/images/covers/a-brief-history-of-time.jpg",
                Category = "Khoa học tự nhiên",
                ShelfLocation = "Khoa học tự nhiên",
                TotalCopies = 3,
                AvailableCopies = 3,
                BorrowCount = 0
            },
            new()
            {
                Id = "22222222-2222-2222-2222-222222222215",
                Title = "Đắc nhân tâm (How to Win Friends and Influence People)",
                Author = "Dale Carnegie",
                CoverImage = "economy",
                CoverImageUrl = "/images/covers/how-to-win-friends.jpg",
                Category = "Kỹ năng sống",
                ShelfLocation = "Kỹ năng sống",
                TotalCopies = 3,
                AvailableCopies = 3,
                BorrowCount = 0
            },
            new()
            {
                Id = "22222222-2222-2222-2222-222222222219",
                Title = "Clean Code – Mã sạch và nghệ thuật phát triển phần mềm",
                Author = "Robert C. Martin",
                CoverImage = "tech",
                CoverImageUrl = "/images/covers/clean-code.jpg",
                Category = "Công nghệ thông tin",
                ShelfLocation = "STEM & Sáng tạo",
                TotalCopies = 3,
                AvailableCopies = 3,
                BorrowCount = 0
            },
            new()
            {
                Id = "22222222-2222-2222-2222-222222222227",
                Title = "Steve Jobs",
                Author = "Walter Isaacson",
                CoverImage = "tech",
                CoverImageUrl = "/images/covers/steve-jobs.jpg",
                Category = "Danh nhân",
                ShelfLocation = "Danh nhân thế giới",
                TotalCopies = 3,
                AvailableCopies = 3,
                BorrowCount = 0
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

        return new HomeLandingViewModel
        {
            FeaturedBooks = featured,
            Shelves = shelves
        };
    }
}
