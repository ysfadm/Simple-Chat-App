using Microsoft.AspNetCore.SignalR;

namespace ChatServer.Hubs
{
    public class ChatHub : Hub
    {
        private static readonly Dictionary<string, string> ConnectedUsers = new Dictionary<string, string>();
        private static readonly Dictionary<int, MessageInfo> Messages = new Dictionary<int, MessageInfo>();
        private static readonly Dictionary<int, Dictionary<string, List<string>>> Reactions = new Dictionary<int, Dictionary<string, List<string>>>();
        private static int _messageIdCounter = 0;

        #region Connection Methods

        public async Task JoinChat(string username)
        {
            ConnectedUsers[Context.ConnectionId] = username;
            await Clients.Others.SendAsync("UserJoined", username);
            await UpdateUsersList();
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

        #endregion

        #region Message Methods

        public async Task SendMessage(string username, string message)
        {
            int messageId = ++_messageIdCounter;
            
            Messages[messageId] = new MessageInfo
            {
                Id = messageId,
                Username = username,
                Content = message,
                Timestamp = DateTime.Now,
                IsDeleted = false
            };

            await Clients.All.SendAsync("ReceiveMessage", username, message, DateTime.Now, messageId);
        }

        public async Task EditMessage(int messageId, string newContent)
        {
            if (Messages.ContainsKey(messageId))
            {
                var msg = Messages[messageId];
                var username = ConnectedUsers.GetValueOrDefault(Context.ConnectionId);
                
                if (msg.Username == username)
                {
                    msg.Content = newContent;
                    msg.IsEdited = true;
                    msg.EditedAt = DateTime.Now;

                    await Clients.All.SendAsync("MessageEdited", messageId, newContent);
                }
            }
        }

        public async Task DeleteMessage(int messageId)
        {
            if (Messages.ContainsKey(messageId))
            {
                var msg = Messages[messageId];
                var username = ConnectedUsers.GetValueOrDefault(Context.ConnectionId);
                
                if (msg.Username == username)
                {
                    msg.IsDeleted = true;
                    msg.Content = "This message was deleted";

                    await Clients.All.SendAsync("MessageDeleted", messageId);
                }
            }
        }

        #endregion

        #region Typing Indicator

        public async Task UserTyping(string username)
        {
            await Clients.Others.SendAsync("UserTyping", username);
        }

        public async Task UserStoppedTyping(string username)
        {
            await Clients.Others.SendAsync("UserStoppedTyping", username);
        }

        #endregion

        #region Reactions

        public async Task AddReaction(int messageId, string emoji, string username)
        {
            if (!Reactions.ContainsKey(messageId))
            {
                Reactions[messageId] = new Dictionary<string, List<string>>();
            }

            if (!Reactions[messageId].ContainsKey(emoji))
            {
                Reactions[messageId][emoji] = new List<string>();
            }

            if (!Reactions[messageId][emoji].Contains(username))
            {
                Reactions[messageId][emoji].Add(username);
                await Clients.All.SendAsync("ReactionAdded", messageId, emoji, username);
            }
        }

        public async Task RemoveReaction(int messageId, string emoji, string username)
        {
            if (Reactions.ContainsKey(messageId) && 
                Reactions[messageId].ContainsKey(emoji))
            {
                Reactions[messageId][emoji].Remove(username);
                
                if (Reactions[messageId][emoji].Count == 0)
                {
                    Reactions[messageId].Remove(emoji);
                }

                await Clients.All.SendAsync("ReactionRemoved", messageId, emoji, username);
            }
        }

        #endregion

        #region File Methods

        public async Task SendFile(string username, string fileName, byte[] fileData, string fileType)
        {
            await Clients.All.SendAsync("ReceiveFile", username, fileName, fileData, fileType, DateTime.Now);
        }

        #endregion

        #region Helper Classes

        private class MessageInfo
        {
            public int Id { get; set; }
            public string Username { get; set; } = string.Empty;
            public string Content { get; set; } = string.Empty;
            public DateTime Timestamp { get; set; }
            public bool IsEdited { get; set; }
            public DateTime? EditedAt { get; set; }
            public bool IsDeleted { get; set; }
        }

        #endregion
    }
}
