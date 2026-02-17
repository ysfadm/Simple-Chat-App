using System.Media;

namespace Simple_Chat_App.Services
{
    public class NotificationService
    {
        private static NotificationService? _instance;
        private bool _notificationsEnabled = true;
        private bool _soundEnabled = true;

        private NotificationService() { }

        public static NotificationService Instance
        {
            get
            {
                _instance ??= new NotificationService();
                return _instance;
            }
        }

        public bool NotificationsEnabled
        {
            get => _notificationsEnabled;
            set => _notificationsEnabled = value;
        }

        public bool SoundEnabled
        {
            get => _soundEnabled;
            set => _soundEnabled = value;
        }

        /// <summary>
        /// Yeni mesaj bildirimi göster
        /// </summary>
        public void ShowMessageNotification(string username, string message, bool isCurrentUser = false)
        {
            if (!_notificationsEnabled || isCurrentUser)
                return;

            // Ses çal
            PlayNotificationSound();

            // Windows bildirim balonu göster
            ShowBalloonTip(
                "New Message",
                $"{username}: {TruncateMessage(message, 50)}",
                ToolTipIcon.Info
            );
        }

        /// <summary>
        /// Dosya alındı bildirimi
        /// </summary>
        public void ShowFileReceivedNotification(string username, string fileName)
        {
            if (!_notificationsEnabled)
                return;

            PlayNotificationSound();

            ShowBalloonTip(
                "File Received",
                $"{username} sent you a file: {fileName}",
                ToolTipIcon.Info
            );
        }

        /// <summary>
        /// Kullanıcı giriş bildirimi
        /// </summary>
        public void ShowUserJoinedNotification(string username)
        {
            if (!_notificationsEnabled)
                return;

            ShowBalloonTip(
                "User Joined",
                $"{username} joined the chat",
                ToolTipIcon.Info
            );
        }

        /// <summary>
        /// Kullanıcı çıkış bildirimi
        /// </summary>
        public void ShowUserLeftNotification(string username)
        {
            if (!_notificationsEnabled)
                return;

            ShowBalloonTip(
                "User Left",
                $"{username} left the chat",
                ToolTipIcon.Warning
            );
        }

        /// <summary>
        /// Özel bildirim göster
        /// </summary>
        public void ShowCustomNotification(string title, string message, bool playSound = true)
        {
            if (!_notificationsEnabled)
                return;

            if (playSound)
                PlayNotificationSound();

            ShowBalloonTip(title, message, ToolTipIcon.Info);
        }

        /// <summary>
        /// Bildirim sesi çal
        /// </summary>
        private void PlayNotificationSound()
        {
            if (!_soundEnabled)
                return;

            try
            {
                SystemSounds.Beep.Play();
            }
            catch
            {
                // Ses çalma hatası yok say
            }
        }

        /// <summary>
        /// Windows bildirim balonu göster
        /// </summary>
        private void ShowBalloonTip(string title, string text, ToolTipIcon icon)
        {
            try
            {
                // NotifyIcon üzerinden gösterilecek (Form1'de tanımlanacak)
                // Bu metod Form1'den çağrılacak event ile tetiklenecek
                OnNotificationRequested?.Invoke(title, text, icon);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Notification error: {ex.Message}");
            }
        }

        /// <summary>
        /// Mesajı kısalt
        /// </summary>
        private string TruncateMessage(string message, int maxLength)
        {
            if (string.IsNullOrEmpty(message))
                return string.Empty;

            if (message.Length <= maxLength)
                return message;

            return message.Substring(0, maxLength) + "...";
        }

        /// <summary>
        /// Bildirim istendi event'i
        /// </summary>
        public event Action<string, string, ToolTipIcon>? OnNotificationRequested;
    }
}
