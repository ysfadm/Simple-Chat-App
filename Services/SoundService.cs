using System.Media;
using System.Runtime.InteropServices;

namespace Simple_Chat_App.Services
{
    public enum SoundEffect
    {
        MessageSent,
        MessageReceived,
        UserJoined,
        UserLeft,
        Notification,
        Error,
        Success,
        TypeSound
    }

    public class SoundService
    {
        private static SoundService? _instance;
        private bool _soundEnabled = true;
        private DateTime _lastSoundTime = DateTime.MinValue;
        private const int MinSoundIntervalMs = 100; // Ses throttling

        // Windows system sounds import
        [DllImport("winmm.dll")]
        private static extern bool PlaySound(string pszSound, IntPtr hmod, uint fdwSound);

        private const uint SND_ASYNC = 0x0001;
        private const uint SND_FILENAME = 0x00020000;

        private SoundService() { }

        public static SoundService Instance
        {
            get
            {
                _instance ??= new SoundService();
                return _instance;
            }
        }

        public bool SoundEnabled
        {
            get => _soundEnabled;
            set => _soundEnabled = value;
        }

        /// <summary>
        /// Ses efekti çal
        /// </summary>
        public void PlaySound(SoundEffect effect)
        {
            if (!_soundEnabled)
                return;

            // Throttling
            var now = DateTime.Now;
            if ((now - _lastSoundTime).TotalMilliseconds < MinSoundIntervalMs)
                return;

            _lastSoundTime = now;

            Task.Run(() =>
            {
                try
                {
                    switch (effect)
                    {
                        case SoundEffect.MessageSent:
                            SystemSounds.Beep.Play();
                            break;

                        case SoundEffect.MessageReceived:
                            SystemSounds.Asterisk.Play();
                            break;

                        case SoundEffect.UserJoined:
                            SystemSounds.Exclamation.Play();
                            break;

                        case SoundEffect.UserLeft:
                            SystemSounds.Hand.Play();
                            break;

                        case SoundEffect.Notification:
                            SystemSounds.Asterisk.Play();
                            break;

                        case SoundEffect.Error:
                            SystemSounds.Hand.Play();
                            break;

                        case SoundEffect.Success:
                            SystemSounds.Exclamation.Play();
                            break;

                        case SoundEffect.TypeSound:
                            // Hafif tıklama sesi için system beep
                            Console.Beep(800, 50);
                            break;
                    }
                }
                catch
                {
                    // Ses çalma hatası - sessizce yok say
                }
            });
        }

        /// <summary>
        /// Custom ses dosyası çal (gelecek için)
        /// </summary>
        public void PlayCustomSound(string soundFilePath)
        {
            if (!_soundEnabled || !File.Exists(soundFilePath))
                return;

            Task.Run(() =>
            {
                try
                {
                    using (var player = new SoundPlayer(soundFilePath))
                    {
                        player.Play();
                    }
                }
                catch
                {
                    // Ses çalma hatası
                }
            });
        }

        /// <summary>
        /// Notification için Windows sistem sesi çal
        /// </summary>
        public void PlayWindowsNotificationSound()
        {
            if (!_soundEnabled)
                return;

            Task.Run(() =>
            {
                try
                {
                    // Windows bildirim sesi
                    PlaySound(@"C:\Windows\Media\notify.wav", IntPtr.Zero, SND_FILENAME | SND_ASYNC);
                }
                catch
                {
                    // Fallback to system sound
                    SystemSounds.Asterisk.Play();
                }
            });
        }

        /// <summary>
        /// Ses seviyesi test et
        /// </summary>
        public void TestSound()
        {
            PlaySound(SoundEffect.Notification);
        }
    }
}
