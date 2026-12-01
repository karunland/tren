using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using RayTrace.Api.Helper;

namespace RayTrace.Api.Hubs;

[Authorize]
public sealed class DashboardHub(
    ConsoleUi ui) : Hub
{
    public override Task OnConnectedAsync()
    {
        ui.Event(DateTime.UtcNow.AddHours(3).ToString("HH:mm:ss"), $"frontend connected connectionId: {Context.ConnectionId}");
        return base.OnConnectedAsync();
    }

    public override Task OnDisconnectedAsync(Exception? exception)
    {
        ui.Event(DateTime.UtcNow.AddHours(3).ToString("HH:mm:ss"), $"frontend disconnected connectionId: {Context.ConnectionId}");
        return base.OnDisconnectedAsync(exception);
    }
}
