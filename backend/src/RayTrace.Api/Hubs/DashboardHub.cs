using Microsoft.AspNetCore.SignalR;
using RayTrace.Api.Helper;

namespace RayTrace.Api.Hubs;

public sealed class DashboardHub(ConsoleUi ui) : Hub
{
    public override Task OnConnectedAsync()
    {
        ui.Event(DateTime.UtcNow.AddHours(3).ToString("HH:mm:ss"), $"frontend baglandi: {Context.ConnectionId}");
        return base.OnConnectedAsync();
    }
}