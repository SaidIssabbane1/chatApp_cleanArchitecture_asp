using chatApp.Application.Common.Interfaces;
using chatApp.Web.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace chatApp.Web.Services;

public class ChatNotifier : IChatNotifier
{
    private readonly IHubContext<ChatHub> _hubContext;

    public ChatNotifier(IHubContext<ChatHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public Task BroadcastMessageAsync(string? user, string? text, DateTime sentAt, CancellationToken cancellationToken)
    {
        return _hubContext.Clients.All.SendAsync("ReceiveMessage", new
        {
            SenderId = user,
            Content = text,
            SentAt = sentAt
        }, cancellationToken);
    }
}


