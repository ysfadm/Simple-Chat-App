using Microsoft.AspNetCore.SignalR;

namespace ChatServer.Hubs
{
    public class ChatHub : Hub
    {
        private static readonly Dictionary<string, string> ConnectedUsers = new Dictionary<string, string>();

        public async Task JoinChat(string username)
        {
            ConnectedUsers[Context.ConnectionId] = username;
            await Clients.Others.SendAsync("UserJoined", username);
            await UpdateUsersList();
        }

        public async Task SendMessage(string username, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", username, message, DateTime.Now);
        }

        public async Task LeaveChat(string username)
        {
            if (ConnectedUsers.ContainsKey(Context.ConnectionId))
            {
                ConnectedUsers.Remove(Context.ConnectionId);
                await Clients.Others.SendAsync("UserLeft", username);
                await UpdateUsersList();
            }
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            if (ConnectedUsers.TryGetValue(Context.ConnectionId, out string? username))
            {
                ConnectedUsers.Remove(Context.ConnectionId);
                await Clients.Others.SendAsync("UserLeft", username);
                await UpdateUsersList();
            }
            await base.OnDisconnectedAsync(exception);
        }

        private async Task UpdateUsersList()
        {
            var users = ConnectedUsers.Values.ToList();
            await Clients.All.SendAsync("UpdateUsersList", users);
        }
    }
}
