using Library.Client.Web.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Library.Client.Web.Hubs;

[Authorize]
public class NotificationHub : Hub
{
    public const string LibrariansGroup = "librarians";

    public static string UserGroup(Guid userId) => $"user:{userId}";

    public override async Task OnConnectedAsync()
    {
        var userId = Context.User?.GetUserId();
        if (userId is not null)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, UserGroup(userId.Value));
        }

        if (Context.User?.IsLibrarian() == true)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, LibrariansGroup);
        }

        await base.OnConnectedAsync();
    }
}
