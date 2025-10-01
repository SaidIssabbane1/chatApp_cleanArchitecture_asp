using Microsoft.AspNetCore.SignalR;

namespace chatApp.Web.Hubs;

public class ChatHub : Hub
{
    // 1️⃣ Send a message to everyone in a chat room
    public async Task SendMessage(string User, string Text)
    {
        await Clients.All.SendAsync("ReceiveMessage", new
        {
            SenderId = User,
            Content = Text,
            SentAt = DateTime.UtcNow
        });
    }

    // 2️⃣ Join a chat room (group)
    public async Task JoinChat(string chatId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, chatId);
    }

    // 3️⃣ Leave a chat room
    public async Task LeaveChat(string chatId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, chatId);
    }
}
