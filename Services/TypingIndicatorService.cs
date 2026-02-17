namespace Simple_Chat_App.Services
{
    public class TypingIndicatorService
    {
        private static TypingIndicatorService? _instance;
        private readonly Dictionary<string, DateTime> _typingUsers = new Dictionary<string, DateTime>();
        private System.Threading.Timer? _cleanupTimer;

        private TypingIndicatorService()
        {
            // Her 2 saniyede bir eski typing indicatorları temizle
            _cleanupTimer = new System.Threading.Timer(CleanupOldIndicators, null, TimeSpan.Zero, TimeSpan.FromSeconds(2));
        }

        public static TypingIndicatorService Instance
        {
            get
            {
                _instance ??= new TypingIndicatorService();
                return _instance;
            }
        }

        public event Action<List<string>>? TypingUsersChanged;

        /// <summary>
        /// Kullanıcı yazıyor olarak işaretle
        /// </summary>
        public void SetUserTyping(string username)
        {
            lock (_typingUsers)
            {
                _typingUsers[username] = DateTime.Now;
            }
            NotifyTypingUsersChanged();
        }

        /// <summary>
        /// Kullanıcı yazmayı durdurdu
        /// </summary>
        public void SetUserStoppedTyping(string username)
        {
            lock (_typingUsers)
            {
                _typingUsers.Remove(username);
            }
            NotifyTypingUsersChanged();
        }

        /// <summary>
        /// Şu anda yazan kullanıcıları al
        /// </summary>
        public List<string> GetTypingUsers()
        {
            lock (_typingUsers)
            {
                return _typingUsers.Keys.ToList();
            }
        }

        /// <summary>
        /// Typing indicator metni oluştur
        /// </summary>
        public string GetTypingIndicatorText()
        {
            var typingUsers = GetTypingUsers();
            
            if (typingUsers.Count == 0)
                return string.Empty;
            
            if (typingUsers.Count == 1)
                return $"{typingUsers[0]} is typing...";
            
            if (typingUsers.Count == 2)
                return $"{typingUsers[0]} and {typingUsers[1]} are typing...";
            
            return $"{typingUsers[0]}, {typingUsers[1]} and {typingUsers.Count - 2} others are typing...";
        }

        private void CleanupOldIndicators(object? state)
        {
            var cutoffTime = DateTime.Now.AddSeconds(-3); // 3 saniyeden eski olanları temizle
            bool changed = false;

            lock (_typingUsers)
            {
                var oldUsers = _typingUsers.Where(kvp => kvp.Value < cutoffTime).Select(kvp => kvp.Key).ToList();
                
                foreach (var user in oldUsers)
                {
                    _typingUsers.Remove(user);
                    changed = true;
                }
            }

            if (changed)
            {
                NotifyTypingUsersChanged();
            }
        }

        private void NotifyTypingUsersChanged()
        {
            TypingUsersChanged?.Invoke(GetTypingUsers());
        }

        public void Dispose()
        {
            _cleanupTimer?.Dispose();
        }
    }
}
