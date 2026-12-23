using Library.Contracts.Enums;

namespace Library.Client.Web.Helpers;

public static class LibraryDisplayExtensions
{
    public static string ToLabel(this NotificationType type) => type switch
    {
        NotificationType.HoldAvailable => "Sách đã được giữ",
        NotificationType.WaitlistOffered => "Đến lượt nhận sách",
        NotificationType.DueSoon => "Sắp đến hạn trả",
        NotificationType.Overdue => "Đã quá hạn",
        NotificationType.Transfer => "Luân chuyển",
        NotificationType.Renewed => "Gia hạn",
        _ => "Thông báo"
    };

    public static string ToLabel(this TransferStatus status) => status switch
    {
        TransferStatus.Pending => "Chờ duyệt",
        TransferStatus.Approved => "Đã duyệt",
        TransferStatus.Completed => "Hoàn tất",
        TransferStatus.Rejected => "Từ chối",
        _ => status.ToString()
    };

    public static string ToBadgeClass(this TransferStatus status) => status switch
    {
        TransferStatus.Pending => "text-bg-warning",
        TransferStatus.Approved => "text-bg-info",
        TransferStatus.Completed => "text-bg-success",
        TransferStatus.Rejected => "text-bg-danger",
        _ => "text-bg-secondary"
    };

    public static string ToLabel(this BookCopyStatus status) => status switch
    {
        BookCopyStatus.Available => "Sẵn sàng",
        BookCopyStatus.Reserved => "Đang giữ",
        BookCopyStatus.Borrowed => "Đang mượn",
        BookCopyStatus.Lost => "Thất lạc",
        BookCopyStatus.InTransit => "Đang luân chuyển",
        _ => status.ToString()
    };

    public static string ToBadgeClass(this BookCopyStatus status) => status switch
    {
        BookCopyStatus.Available => "text-bg-success",
        BookCopyStatus.Reserved => "text-bg-info",
        BookCopyStatus.Borrowed => "text-bg-primary",
        BookCopyStatus.Lost => "text-bg-danger",
        BookCopyStatus.InTransit => "text-bg-dark",
        _ => "text-bg-secondary"
    };
}
