using Library.Client.Web.Helpers;
using Library.Contracts.Enums;

namespace Library.Tests;

public class ReservationStatusExtensionsTests
{
    [Theory]
    [InlineData(ReservationStatus.Pending, "Chờ xử lý")]
    [InlineData(ReservationStatus.Reserved, "Đã giữ sách")]
    [InlineData(ReservationStatus.Rejected, "Từ chối")]
    [InlineData(ReservationStatus.Borrowed, "Đang mượn")]
    [InlineData(ReservationStatus.Returned, "Đã trả")]
    [InlineData(ReservationStatus.Cancelled, "Đã hủy")]
    public void ToLabel_ReturnsVietnameseLabel(ReservationStatus status, string expected)
    {
        Assert.Equal(expected, status.ToLabel());
    }

    [Theory]
    [InlineData(ReservationStatus.Pending, "text-bg-warning")]
    [InlineData(ReservationStatus.Reserved, "text-bg-info")]
    [InlineData(ReservationStatus.Rejected, "text-bg-danger")]
    [InlineData(ReservationStatus.Borrowed, "text-bg-primary")]
    [InlineData(ReservationStatus.Returned, "text-bg-success")]
    [InlineData(ReservationStatus.Cancelled, "text-bg-secondary")]
    public void ToBadgeClass_ReturnsBootstrapClass(ReservationStatus status, string expected)
    {
        Assert.Equal(expected, status.ToBadgeClass());
    }
}
