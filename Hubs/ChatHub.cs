using Microsoft.AspNetCore.SignalR;

namespace ChatApp.Hubs
{
    public class ChatHub : Hub
    {
        // Join a chat room
        public async Task JoinChat(string chatId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, chatId);
        }

        // Leave chat room (optional but good)
        public async Task LeaveChat(string chatId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, chatId);
        }

        // Send message to a specific chat room
        public async Task SendMessage(string chatId, string user, string message)
        {
            await Clients.Group(chatId)
                .SendAsync("ReceiveMessage", user, message);
        }

        // Optional: Broadcast message to all connected users
        public async Task Broadcast(string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", "System", message);
        }
    }
}
