namespace Simple_Chat_App.Services
{
    public class KeyboardShortcut
    {
        public Keys Key { get; set; }
        public bool Ctrl { get; set; }
        public bool Alt { get; set; }
        public bool Shift { get; set; }
        public string Description { get; set; } = string.Empty;
        public Action Action { get; set; } = () => { };

        public bool Matches(Keys key, bool ctrl, bool alt, bool shift)
        {
            return Key == key && Ctrl == ctrl && Alt == alt && Shift == shift;
        }

        public string GetDisplayText()
        {
            var parts = new List<string>();
            if (Ctrl) parts.Add("Ctrl");
            if (Alt) parts.Add("Alt");
            if (Shift) parts.Add("Shift");
            parts.Add(Key.ToString());
            return string.Join(" + ", parts);
        }
    }

    public class KeyboardShortcutService
    {
        private static KeyboardShortcutService? _instance;
        private readonly List<KeyboardShortcut> _shortcuts = new List<KeyboardShortcut>();
        private bool _enabled = true;

        private KeyboardShortcutService() { }

        public static KeyboardShortcutService Instance
        {
            get
            {
                _instance ??= new KeyboardShortcutService();
                return _instance;
            }
        }

        public bool Enabled
        {
            get => _enabled;
            set => _enabled = value;
        }

        /// <summary>
        /// Kısayol ekle
        /// </summary>
        public void RegisterShortcut(Keys key, bool ctrl, bool alt, bool shift, string description, Action action)
        {
            var shortcut = new KeyboardShortcut
            {
                Key = key,
                Ctrl = ctrl,
                Alt = alt,
                Shift = shift,
                Description = description,
                Action = action
            };

            _shortcuts.Add(shortcut);
        }

        /// <summary>
        /// Kolay kısayol ekleme
        /// </summary>
        public void RegisterCtrlShortcut(Keys key, string description, Action action)
        {
            RegisterShortcut(key, true, false, false, description, action);
        }

        /// <summary>
        /// Tüm kısayolları temizle
        /// </summary>
        public void ClearShortcuts()
        {
            _shortcuts.Clear();
        }

        /// <summary>
        /// Tuş kombinasyonunu kontrol et ve action çalıştır
        /// </summary>
        public bool ProcessKeyPress(KeyEventArgs e)
        {
            if (!_enabled)
                return false;

            var ctrl = e.Control;
            var alt = e.Alt;
            var shift = e.Shift;
            var key = e.KeyCode;

            var shortcut = _shortcuts.FirstOrDefault(s => s.Matches(key, ctrl, alt, shift));

            if (shortcut != null)
            {
                shortcut.Action?.Invoke();
                e.Handled = true;
                e.SuppressKeyPress = true;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Kısayol listesini al
        /// </summary>
        public List<KeyboardShortcut> GetAllShortcuts()
        {
            return _shortcuts.ToList();
        }

        /// <summary>
        /// Kısayol yardım metni oluştur
        /// </summary>
        public string GetShortcutsHelpText()
        {
            if (_shortcuts.Count == 0)
                return "No shortcuts registered.";

            var lines = new List<string> { "Keyboard Shortcuts:", "" };
            
            foreach (var shortcut in _shortcuts)
            {
                lines.Add($"{shortcut.GetDisplayText(),-20} - {shortcut.Description}");
            }

            return string.Join(Environment.NewLine, lines);
        }

        /// <summary>
        /// Default kısayolları kaydet
        /// </summary>
        public void RegisterDefaultShortcuts(
            Action? toggleTheme = null,
            Action? openSettings = null,
            Action? search = null,
            Action? clearChat = null,
            Action? showHelp = null,
            Action? focusInput = null,
            Action? sendMessage = null)
        {
            ClearShortcuts();

            if (toggleTheme != null)
                RegisterCtrlShortcut(Keys.D, "Toggle Dark Mode", toggleTheme);

            if (openSettings != null)
                RegisterCtrlShortcut(Keys.Oemcomma, "Open Settings", openSettings);

            if (search != null)
                RegisterCtrlShortcut(Keys.F, "Search Messages", search);

            if (clearChat != null)
                RegisterShortcut(Keys.L, true, false, false, "Clear Chat", clearChat);

            if (showHelp != null)
                RegisterShortcut(Keys.OemQuestion, false, false, true, "Show Help (Shift + ?)", showHelp);

            if (focusInput != null)
                RegisterCtrlShortcut(Keys.K, "Focus Input", focusInput);

            if (sendMessage != null)
                RegisterShortcut(Keys.Enter, false, false, false, "Send Message", sendMessage);
        }
    }
}
