using Library.Contracts.Enums;

namespace Library.Client.Web.Helpers;

public static class ReservationStatusExtensions
{
    public static string ToLabel(this ReservationStatus status) => status switch
    {
        ReservationStatus.Pending => "Chờ xử lý",
        ReservationStatus.Reserved => "Đã giữ sách",
        ReservationStatus.Rejected => "Từ chối",
        ReservationStatus.Borrowed => "Đang mượn",
        ReservationStatus.Returned => "Đã trả",
        ReservationStatus.Cancelled => "Đã hủy",
        ReservationStatus.Waitlisted => "Chờ sách",
        _ => status.ToString()
    };

    public static string ToBadgeClass(this ReservationStatus status) => status switch
    {
        ReservationStatus.Pending => "text-bg-warning",
        ReservationStatus.Reserved => "text-bg-info",
        ReservationStatus.Rejected => "text-bg-danger",
        ReservationStatus.Borrowed => "text-bg-primary",
        ReservationStatus.Returned => "text-bg-success",
        ReservationStatus.Cancelled => "text-bg-secondary",
        ReservationStatus.Waitlisted => "text-bg-dark",
        _ => "text-bg-secondary"
    };
}
