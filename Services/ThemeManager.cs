namespace Simple_Chat_App.Services
{
    public enum AppTheme
    {
        Light,
        Dark
    }

    public class ThemeManager
    {
        private static ThemeManager? _instance;
        private AppTheme _currentTheme = AppTheme.Light;

        private ThemeManager() { }

        public static ThemeManager Instance
        {
            get
            {
                _instance ??= new ThemeManager();
                return _instance;
            }
        }

        public AppTheme CurrentTheme
        {
            get => _currentTheme;
            set
            {
                if (_currentTheme != value)
                {
                    _currentTheme = value;
                    OnThemeChanged?.Invoke(value);
                }
            }
        }

        public event Action<AppTheme>? OnThemeChanged;

        // Light Theme Colors
        public static class LightTheme
        {
            public static readonly Color Background = Color.White;
            public static readonly Color Foreground = Color.Black;
            public static readonly Color ChatBackground = Color.White;
            public static readonly Color InputBackground = Color.White;
            public static readonly Color ButtonBackground = Color.FromArgb(0, 122, 204);
            public static readonly Color ButtonForeground = Color.White;
            public static readonly Color SecondaryButton = Color.FromArgb(108, 117, 125);
            public static readonly Color DangerButton = Color.FromArgb(220, 53, 69);
            public static readonly Color SuccessButton = Color.FromArgb(40, 167, 69);
            public static readonly Color WarningButton = Color.FromArgb(255, 193, 7);
            public static readonly Color UserMessage = Color.Blue;
            public static readonly Color OtherMessage = Color.DarkGreen;
            public static readonly Color SystemMessage = Color.Gray;
            public static readonly Color Timestamp = Color.Gray;
            public static readonly Color BorderColor = Color.FromArgb(200, 200, 200);
        }

        // Dark Theme Colors
        public static class DarkTheme
        {
            public static readonly Color Background = Color.FromArgb(32, 33, 35);
            public static readonly Color Foreground = Color.FromArgb(220, 220, 220);
            public static readonly Color ChatBackground = Color.FromArgb(43, 44, 46);
            public static readonly Color InputBackground = Color.FromArgb(54, 57, 63);
            public static readonly Color ButtonBackground = Color.FromArgb(0, 122, 204);
            public static readonly Color ButtonForeground = Color.White;
            public static readonly Color SecondaryButton = Color.FromArgb(88, 101, 242);
            public static readonly Color DangerButton = Color.FromArgb(237, 66, 69);
            public static readonly Color SuccessButton = Color.FromArgb(67, 181, 129);
            public static readonly Color WarningButton = Color.FromArgb(250, 166, 26);
            public static readonly Color UserMessage = Color.FromArgb(88, 101, 242);
            public static readonly Color OtherMessage = Color.FromArgb(67, 181, 129);
            public static readonly Color SystemMessage = Color.FromArgb(150, 150, 150);
            public static readonly Color Timestamp = Color.FromArgb(120, 120, 120);
            public static readonly Color BorderColor = Color.FromArgb(60, 60, 60);
        }

        /// <summary>
        /// Tema rengini al
        /// </summary>
        public Color GetColor(string colorName)
        {
            var theme = _currentTheme == AppTheme.Dark ? typeof(DarkTheme) : typeof(LightTheme);
            var field = theme.GetField(colorName);
            return field != null ? (Color)field.GetValue(null)! : Color.Black;
        }

        /// <summary>
        /// Form'a tema uygula
        /// </summary>
        public void ApplyTheme(Form form)
        {
            if (_currentTheme == AppTheme.Dark)
            {
                ApplyDarkTheme(form);
            }
            else
            {
                ApplyLightTheme(form);
            }
        }

        private void ApplyDarkTheme(Control control)
        {
            control.BackColor = DarkTheme.Background;
            control.ForeColor = DarkTheme.Foreground;

            foreach (Control child in control.Controls)
            {
                if (child is TextBox textBox)
                {
                    textBox.BackColor = DarkTheme.InputBackground;
                    textBox.ForeColor = DarkTheme.Foreground;
                }
                else if (child is RichTextBox richTextBox)
                {
                    richTextBox.BackColor = DarkTheme.ChatBackground;
                    richTextBox.ForeColor = DarkTheme.Foreground;
                }
                else if (child is ListBox listBox)
                {
                    listBox.BackColor = DarkTheme.ChatBackground;
                    listBox.ForeColor = DarkTheme.Foreground;
                }
                else if (child is Button button)
                {
                    // Buton renklerini koru, sadece dark theme versiyonunu kullan
                    if (button.BackColor == LightTheme.ButtonBackground)
                        button.BackColor = DarkTheme.ButtonBackground;
                    else if (button.BackColor == LightTheme.DangerButton)
                        button.BackColor = DarkTheme.DangerButton;
                    else if (button.BackColor == LightTheme.SuccessButton)
                        button.BackColor = DarkTheme.SuccessButton;
                    else if (button.BackColor == LightTheme.WarningButton)
                        button.BackColor = DarkTheme.WarningButton;
                    else if (button.BackColor == LightTheme.SecondaryButton)
                        button.BackColor = DarkTheme.SecondaryButton;
                }
                else if (child is Label label)
                {
                    // Title label'ları için özel renk
                    if (label.Font.Bold && label.Font.Size > 12)
                    {
                        label.ForeColor = DarkTheme.ButtonBackground;
                    }
                    else
                    {
                        label.ForeColor = DarkTheme.Foreground;
                    }
                }
                else if (child is Panel || child is GroupBox)
                {
                    ApplyDarkTheme(child);
                }
            }
        }

        private void ApplyLightTheme(Control control)
        {
            control.BackColor = LightTheme.Background;
            control.ForeColor = LightTheme.Foreground;

            foreach (Control child in control.Controls)
            {
                if (child is TextBox textBox)
                {
                    textBox.BackColor = LightTheme.InputBackground;
                    textBox.ForeColor = LightTheme.Foreground;
                }
                else if (child is RichTextBox richTextBox)
                {
                    richTextBox.BackColor = LightTheme.ChatBackground;
                    richTextBox.ForeColor = LightTheme.Foreground;
                }
                else if (child is ListBox listBox)
                {
                    listBox.BackColor = LightTheme.ChatBackground;
                    listBox.ForeColor = LightTheme.Foreground;
                }
                else if (child is Button button)
                {
                    // Buton renklerini koru
                    if (button.BackColor == DarkTheme.ButtonBackground)
                        button.BackColor = LightTheme.ButtonBackground;
                    else if (button.BackColor == DarkTheme.DangerButton)
                        button.BackColor = LightTheme.DangerButton;
                    else if (button.BackColor == DarkTheme.SuccessButton)
                        button.BackColor = LightTheme.SuccessButton;
                    else if (button.BackColor == DarkTheme.WarningButton)
                        button.BackColor = LightTheme.WarningButton;
                    else if (button.BackColor == DarkTheme.SecondaryButton)
                        button.BackColor = LightTheme.SecondaryButton;
                }
                else if (child is Label label)
                {
                    if (label.Font.Bold && label.Font.Size > 12)
                    {
                        label.ForeColor = LightTheme.ButtonBackground;
                    }
                    else
                    {
                        label.ForeColor = LightTheme.Foreground;
                    }
                }
                else if (child is Panel || child is GroupBox)
                {
                    ApplyLightTheme(child);
                }
            }
        }

        /// <summary>
        /// Temayı değiştir
        /// </summary>
        public void ToggleTheme()
        {
            CurrentTheme = CurrentTheme == AppTheme.Light ? AppTheme.Dark : AppTheme.Light;
        }
    }
}
