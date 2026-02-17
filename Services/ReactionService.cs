namespace Simple_Chat_App.Services
{
    public class MessageReaction
    {
        public string Emoji { get; set; } = string.Empty;
        public List<string> Users { get; set; } = new List<string>();
        public int Count => Users.Count;
    }

    public class ReactionService
    {
        private static ReactionService? _instance;
        private readonly Dictionary<int, List<MessageReaction>> _messageReactions = new Dictionary<int, List<MessageReaction>>();

        private ReactionService() { }

        public static ReactionService Instance
        {
            get
            {
                _instance ??= new ReactionService();
                return _instance;
            }
        }

        public event Action<int, List<MessageReaction>>? ReactionsChanged;

        // Popüler reaksiyon emojileri
        public static readonly string[] PopularReactions = { "👍", "❤️", "😂", "😮", "😢", "🎉", "🔥", "👏" };

        /// <summary>
        /// Mesaja reaksiyon ekle
        /// </summary>
        public void AddReaction(int messageId, string emoji, string username)
        {
            if (!_messageReactions.ContainsKey(messageId))
            {
                _messageReactions[messageId] = new List<MessageReaction>();
            }

            var reactions = _messageReactions[messageId];
            var reaction = reactions.FirstOrDefault(r => r.Emoji == emoji);

            if (reaction == null)
            {
                reaction = new MessageReaction { Emoji = emoji };
                reactions.Add(reaction);
            }

            if (!reaction.Users.Contains(username))
            {
                reaction.Users.Add(username);
                NotifyReactionsChanged(messageId);
            }
        }

        /// <summary>
        /// Reaksiyonu kaldır
        /// </summary>
        public void RemoveReaction(int messageId, string emoji, string username)
        {
            if (!_messageReactions.ContainsKey(messageId))
                return;

            var reactions = _messageReactions[messageId];
            var reaction = reactions.FirstOrDefault(r => r.Emoji == emoji);

            if (reaction != null)
            {
                reaction.Users.Remove(username);

                if (reaction.Users.Count == 0)
                {
                    reactions.Remove(reaction);
                }

                NotifyReactionsChanged(messageId);
            }
        }

        /// <summary>
        /// Mesajın reaksiyonlarını al
        /// </summary>
        public List<MessageReaction> GetReactions(int messageId)
        {
            return _messageReactions.ContainsKey(messageId) 
                ? _messageReactions[messageId] 
                : new List<MessageReaction>();
        }

        /// <summary>
        /// Kullanıcının mesaja reaksiyonu var mı?
        /// </summary>
        public bool HasUserReacted(int messageId, string emoji, string username)
        {
            if (!_messageReactions.ContainsKey(messageId))
                return false;

            var reaction = _messageReactions[messageId].FirstOrDefault(r => r.Emoji == emoji);
            return reaction?.Users.Contains(username) ?? false;
        }

        /// <summary>
        /// Reaksiyon toggle (var ise kaldır, yok ise ekle)
        /// </summary>
        public void ToggleReaction(int messageId, string emoji, string username)
        {
            if (HasUserReacted(messageId, emoji, username))
            {
                RemoveReaction(messageId, emoji, username);
            }
            else
            {
                AddReaction(messageId, emoji, username);
            }
        }

        /// <summary>
        /// Reaksiyon özet metni oluştur
        /// </summary>
        public string GetReactionSummary(int messageId)
        {
            var reactions = GetReactions(messageId);
            
            if (reactions.Count == 0)
                return string.Empty;

            var parts = reactions.Select(r => $"{r.Emoji} {r.Count}");
            return string.Join("  ", parts);
        }

        private void NotifyReactionsChanged(int messageId)
        {
            ReactionsChanged?.Invoke(messageId, GetReactions(messageId));
        }
    }
}
