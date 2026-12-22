using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;

namespace EgitimPortali.Hubs
{
    [Authorize(Roles = "Admin")]
    public class NotificationHub : Hub
    {
    }
}