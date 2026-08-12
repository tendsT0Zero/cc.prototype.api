using Microsoft.AspNetCore.SignalR;

namespace cc.falaqfood.api.Hubs;


public class PresenceHub : Hub
{
    public override Task OnConnectedAsync()
    {
        return base.OnConnectedAsync();
    }
}