using ChatMessage = Simple_Chat_App.Models.Message;

namespace Simple_Chat_App.Services
{
    public class MessageHistoryService
    {
        private static readonly List<ChatMessage> MessageHistory = new List<ChatMessage>();
        private static int _messageIdCounter = 1;

        public static void AddMessage(string username, string content, bool isEncrypted)
        {
            var message = new ChatMessage
            {
                Id = _messageIdCounter++,
                Username = username,
                Content = content,
                Timestamp = DateTime.Now,
                IsEncrypted = isEncrypted
            };
            MessageHistory.Add(message);
        }

        public static List<ChatMessage> GetAllMessages()
        {
            return new List<ChatMessage>(MessageHistory);
        }

        public static List<ChatMessage> GetRecentMessages(int count)
        {
            return MessageHistory
                .OrderByDescending(m => m.Timestamp)
                .Take(count)
                .OrderBy(m => m.Timestamp)
                .ToList();
        }

        public static void ClearHistory()
        {
            MessageHistory.Clear();
            _messageIdCounter = 1;
        }
    }
}
