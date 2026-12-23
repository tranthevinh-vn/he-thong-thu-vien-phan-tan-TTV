namespace Library.Contracts.Enums;

public static class WaitlistStatusExtensions
{
    public static string ToLabel(this WaitlistStatus status) => status switch
    {
        WaitlistStatus.Waiting => "Đang chờ",
        WaitlistStatus.Offered => "Đã đến lượt",
        WaitlistStatus.Fulfilled => "Đã nhận sách",
        WaitlistStatus.Cancelled => "Đã hủy",
        WaitlistStatus.Expired => "Hết hạn",
        _ => status.ToString()
    };

    public static string ToBadgeClass(this WaitlistStatus status) => status switch
    {
        WaitlistStatus.Waiting => "text-bg-dark",
        WaitlistStatus.Offered => "text-bg-info",
        WaitlistStatus.Fulfilled => "text-bg-success",
        WaitlistStatus.Cancelled => "text-bg-secondary",
        WaitlistStatus.Expired => "text-bg-danger",
        _ => "text-bg-secondary"
    };
}
