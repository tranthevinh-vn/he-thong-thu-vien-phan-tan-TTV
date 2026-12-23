using Library.Contracts.Dtos;

namespace Library.Client.Web.Models;

public class NotificationsViewModel
{
    public List<NotificationDto> Notifications { get; set; } = new();
    public bool UnreadOnly { get; set; }
}
