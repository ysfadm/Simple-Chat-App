using Simple_Chat_App.Forms;
using Simple_Chat_App.Services;
using Simple_Chat_App.Models;
using System.Drawing;

namespace Simple_Chat_App
{
    public partial class Form1 : Form
    {
        private SignalRService _signalRService;
        private string _currentUsername = string.Empty;
        private Dictionary<int, int> _messagePositions = new Dictionary<int, int>();
        private int _messageIdCounter = 0;

        // Emoji listesi
        private readonly string[] _commonEmojis = { "😊", "😂", "❤️", "👍", "🎉", "🔥", "✨", "💯", "🚀", "😎", "🤔", "😍", "👏", "🙏", "💪" };

        public Form1()
        {
            InitializeComponent();
            
            _signalRService = new SignalRService();
            
            SetupNotifyIcon();
            SetupEventHandlers();
            SetupTheme();
            SetupKeyboardShortcuts();
            InitializeDatabase();
            ShowLoginDialog();
        }

        #region Initialization

        private void SetupNotifyIcon()
        {
            notifyIcon.Icon = SystemIcons.Application;
            notifyIcon.Text = "Chat Application";
            notifyIcon.Visible = true;
            NotificationService.Instance.OnNotificationRequested += ShowNotification;
        }

        private void SetupTheme()
        {
            ThemeManager.Instance.ApplyTheme(this);
            ThemeManager.Instance.OnThemeChanged += OnThemeChanged;
            UpdateThemeButtonText();
        }

        private void SetupKeyboardShortcuts()
        {
            KeyboardShortcutService.Instance.RegisterDefaultShortcuts(
                toggleTheme: () => btnToggleTheme_Click(this, EventArgs.Empty),
                openSettings: () => btnSettings_Click(this, EventArgs.Empty),
                clearChat: () => btnClearHistory_Click(this, EventArgs.Empty),
                showHelp: ShowKeyboardShortcutsHelp,
                focusInput: () => txtMessage.Focus(),
                sendMessage: () => btnSend_Click(this, EventArgs.Empty)
            );
        }

        private void ShowKeyboardShortcutsHelp()
        {
            MessageBox.Show(
                KeyboardShortcutService.Instance.GetShortcutsHelpText(),
                "Keyboard Shortcuts",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private async void InitializeDatabase()
        {
            try
            {
                var recentMessages = await DatabaseService.Instance.GetRecentMessagesAsync(50);
                foreach (var msg in recentMessages)
                {
                    AppendMessage(msg.Username, msg.Content, msg.Timestamp, msg.Id, false);
                }
                
                if (recentMessages.Count > 0)
                {
                    AddSystemMessage($"Loaded {recentMessages.Count} previous messages");
                }
            }
            catch (Exception ex)
            {
                AddSystemMessage($"Error loading messages: {ex.Message}");
            }
        }

        private void ShowLoginDialog()
        {
            using (var loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    _currentUsername = loginForm.Username;
                    lblUsername.Text = $"Welcome, {_currentUsername}!";
                    ConnectToServer();
                }
                else
                {
                    Application.Exit();
                }
            }
        }

        #endregion

        #region Event Handlers Setup

        private void SetupEventHandlers()
        {
            _signalRService.MessageReceived += OnMessageReceived;
            _signalRService.MessageEdited += OnMessageEdited;
            _signalRService.MessageDeleted += OnMessageDeleted;
            _signalRService.FileReceived += OnFileReceived;
            _signalRService.UserJoined += OnUserJoined;
            _signalRService.UserLeft += OnUserLeft;
            _signalRService.UsersListUpdated += OnUsersListUpdated;
            _signalRService.UserTyping += OnUserTyping;
            _signalRService.UserStoppedTyping += OnUserStoppedTyping;
            _signalRService.ReactionAdded += OnReactionAdded;
            _signalRService.ReactionRemoved += OnReactionRemoved;
            _signalRService.Connected += OnConnected;
            _signalRService.Disconnected += OnDisconnected;
            
            TypingIndicatorService.Instance.TypingUsersChanged += OnTypingUsersChanged;
            
            txtChatDisplay.MouseClick += TxtChatDisplay_MouseClick;
        }

        #endregion

        #region Server Connection

        private async void ConnectToServer()
        {
            UpdateStatus("Connecting to server...", Color.Orange);
            
            bool connected = await _signalRService.ConnectAsync(_currentUsername);

            if (connected)
            {
                UpdateStatus("Connected to server", Color.Green);
                AddSystemMessage("You have joined the chat room!");
                SoundService.Instance.PlaySound(SoundEffect.Success);
            }
            else
            {
                UpdateStatus("Failed to connect. Server may be offline.", Color.Red);
                MessageBox.Show(
                    "Failed to connect to the chat server.\n\n" +
                    "Please make sure the SignalR server is running on http://localhost:5000\n\n" +
                    "You can still use the application offline for testing.",
                    "Connection Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        #endregion

        #region SignalR Event Handlers

        private void OnMessageReceived(string username, string message, DateTime timestamp, int messageId)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => OnMessageReceived(username, message, timestamp, messageId)));
                return;
            }

            AppendMessage(username, message, timestamp, messageId, true);
            
            if (username != _currentUsername)
            {
                NotificationService.Instance.ShowMessageNotification(username, message, false);
                SoundService.Instance.PlaySound(SoundEffect.MessageReceived);
            }
        }

        private void OnMessageEdited(int messageId, string newContent)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => OnMessageEdited(messageId, newContent)));
                return;
            }

            AddSystemMessage($"Message {messageId} was edited");
        }

        private void OnMessageDeleted(int messageId)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => OnMessageDeleted(messageId)));
                return;
            }

            AddSystemMessage($"Message {messageId} was deleted");
        }

        private async void OnFileReceived(string username, string fileName, byte[] fileData, string fileType, DateTime timestamp)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => OnFileReceived(username, fileName, fileData, fileType, timestamp)));
                return;
            }

            var fileMessage = new FileMessage
            {
                Username = username,
                FileName = fileName,
                FileType = fileType,
                FileData = fileData,
                FileSize = fileData.Length,
                Timestamp = timestamp,
                IsImage = FileService.IsImageFile(fileName)
            };
            
            await DatabaseService.Instance.SaveFileMessageAsync(fileMessage);

            txtChatDisplay.SelectionStart = txtChatDisplay.TextLength;
            txtChatDisplay.SelectionLength = 0;

            var currentTheme = ThemeManager.Instance.CurrentTheme;
            var timestampColor = currentTheme == AppTheme.Dark ? ThemeManager.DarkTheme.Timestamp : ThemeManager.LightTheme.Timestamp;
            
            txtChatDisplay.SelectionColor = timestampColor;
            txtChatDisplay.SelectionFont = new Font("Segoe UI", 8, FontStyle.Regular);
            txtChatDisplay.AppendText($"[{timestamp:HH:mm:ss}] ");

            txtChatDisplay.SelectionColor = Color.DarkOrange;
            txtChatDisplay.SelectionFont = new Font("Segoe UI", 10, FontStyle.Bold);
            txtChatDisplay.AppendText($"{username} sent a file: ");

            txtChatDisplay.SelectionColor = Color.Blue;
            txtChatDisplay.SelectionFont = new Font("Segoe UI", 10, FontStyle.Underline);
            txtChatDisplay.AppendText($"{fileName} ({FileService.FormatFileSize(fileData.Length)})");
            txtChatDisplay.AppendText("\n");

            if (fileMessage.IsImage)
            {
                try
                {
                    var image = FileService.ByteArrayToImage(fileData);
                    if (image != null)
                    {
                        Clipboard.SetImage(image);
                        txtChatDisplay.AppendText("   [Image preview copied to clipboard]\n");
                    }
                }
                catch { }
            }

            txtChatDisplay.ScrollToCaret();

            if (username != _currentUsername)
            {
                NotificationService.Instance.ShowFileReceivedNotification(username, fileName);
                SoundService.Instance.PlaySound(SoundEffect.Notification);
            }

            var downloadResult = MessageBox.Show(
                $"Download file '{fileName}'?",
                "File Received",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (downloadResult == DialogResult.Yes)
            {
                await FileService.SaveFileAsync(fileMessage);
            }
        }

        private void OnUserJoined(string username)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => OnUserJoined(username)));
                return;
            }

            AddSystemMessage($"{username} joined the chat");
            NotificationService.Instance.ShowUserJoinedNotification(username);
            SoundService.Instance.PlaySound(SoundEffect.UserJoined);
        }

        private void OnUserLeft(string username)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => OnUserLeft(username)));
                return;
            }

            AddSystemMessage($"{username} left the chat");
            NotificationService.Instance.ShowUserLeftNotification(username);
            SoundService.Instance.PlaySound(SoundEffect.UserLeft);
        }

        private void OnUsersListUpdated(List<string> users)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => OnUsersListUpdated(users)));
                return;
            }

            lstUsers.Items.Clear();
            foreach (var user in users)
            {
                lstUsers.Items.Add(user);
            }
            lblOnlineUsers.Text = $"Online Users ({users.Count})";
        }

        private void OnUserTyping(string username)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => OnUserTyping(username)));
                return;
            }

            if (username != _currentUsername)
            {
                TypingIndicatorService.Instance.SetUserTyping(username);
            }
        }

        private void OnUserStoppedTyping(string username)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => OnUserStoppedTyping(username)));
                return;
            }

            TypingIndicatorService.Instance.SetUserStoppedTyping(username);
        }

        private void OnTypingUsersChanged(List<string> typingUsers)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => OnTypingUsersChanged(typingUsers)));
                return;
            }

            lblTypingIndicator.Text = TypingIndicatorService.Instance.GetTypingIndicatorText();
        }

        private void OnReactionAdded(int messageId, string emoji, string username)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => OnReactionAdded(messageId, emoji, username)));
                return;
            }

            ReactionService.Instance.AddReaction(messageId, emoji, username);
            // TODO: UI'da reaction göster
        }

        private void OnReactionRemoved(int messageId, string emoji, string username)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => OnReactionRemoved(messageId, emoji, username)));
                return;
            }

            ReactionService.Instance.RemoveReaction(messageId, emoji, username);
            // TODO: UI'da reaction kaldır
        }

        private void OnConnected()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(OnConnected));
                return;
            }

            UpdateStatus("Connected to server", Color.Green);
        }

        private void OnDisconnected()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(OnDisconnected));
                return;
            }

            UpdateStatus("Disconnected from server", Color.Red);
        }

        #endregion

        #region Message Display

        private void AppendMessage(string username, string message, DateTime timestamp, int messageId, bool showNotification)
        {
            int startPosition = txtChatDisplay.TextLength;
            _messagePositions[messageId] = startPosition;

            var currentTheme = ThemeManager.Instance.CurrentTheme;
            var timestampColor = currentTheme == AppTheme.Dark ? ThemeManager.DarkTheme.Timestamp : ThemeManager.LightTheme.Timestamp;
            var userColor = username == _currentUsername 
                ? (currentTheme == AppTheme.Dark ? ThemeManager.DarkTheme.UserMessage : ThemeManager.LightTheme.UserMessage)
                : (currentTheme == AppTheme.Dark ? ThemeManager.DarkTheme.OtherMessage : ThemeManager.LightTheme.OtherMessage);
            var contentColor = currentTheme == AppTheme.Dark ? ThemeManager.DarkTheme.Foreground : ThemeManager.LightTheme.Foreground;

            txtChatDisplay.SelectionStart = txtChatDisplay.TextLength;
            txtChatDisplay.SelectionLength = 0;

            txtChatDisplay.SelectionColor = timestampColor;
            txtChatDisplay.SelectionFont = new Font("Segoe UI", 8, FontStyle.Regular);
            txtChatDisplay.AppendText($"[{timestamp:HH:mm:ss}] ");

            txtChatDisplay.SelectionColor = userColor;
            txtChatDisplay.SelectionFont = new Font("Segoe UI", 10, FontStyle.Bold);
            txtChatDisplay.AppendText($"{username}: ");

            txtChatDisplay.SelectionColor = contentColor;
            txtChatDisplay.SelectionFont = new Font("Segoe UI", 10, FontStyle.Regular);
            txtChatDisplay.AppendText($"{message}\n");

            txtChatDisplay.ScrollToCaret();
        }

        private void AddSystemMessage(string message)
        {
            var currentTheme = ThemeManager.Instance.CurrentTheme;
            var systemColor = currentTheme == AppTheme.Dark ? ThemeManager.DarkTheme.SystemMessage : ThemeManager.LightTheme.SystemMessage;

            txtChatDisplay.SelectionStart = txtChatDisplay.TextLength;
            txtChatDisplay.SelectionLength = 0;

            txtChatDisplay.SelectionColor = systemColor;
            txtChatDisplay.SelectionFont = new Font("Segoe UI", 9, FontStyle.Italic);
            txtChatDisplay.AppendText($"*** {message} ***\n");

            txtChatDisplay.ScrollToCaret();
        }

        #endregion

        #region Message Context Menu

        private void TxtChatDisplay_MouseClick(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var contextMenu = new ContextMenuStrip();
                
                contextMenu.Items.Add("📋 Copy", null, (s, args) => CopySelectedText());
                contextMenu.Items.Add("-");
                
                if (IsOwnMessage())
                {
                    contextMenu.Items.Add("✏️ Edit Message", null, async (s, args) => await EditSelectedMessage());
                    contextMenu.Items.Add("🗑️ Delete Message", null, async (s, args) => await DeleteSelectedMessage());
                    contextMenu.Items.Add("-");
                }
                
                // Reaction submenu
                var reactionMenu = new ToolStripMenuItem("📍 Add Reaction");
                foreach (var emoji in ReactionService.PopularReactions)
                {
                    var emojiItem = new ToolStripMenuItem(emoji);
                    emojiItem.Click += async (s, args) => await AddReactionToMessage(emoji);
                    reactionMenu.DropDownItems.Add(emojiItem);
                }
                contextMenu.Items.Add(reactionMenu);
                contextMenu.Items.Add("-");
                
                contextMenu.Items.Add("🗑️ Clear All Messages", null, async (s, args) => await ClearAllMessages());
                
                contextMenu.Show(txtChatDisplay, e.Location);
            }
        }

        private void CopySelectedText()
        {
            if (!string.IsNullOrEmpty(txtChatDisplay.SelectedText))
            {
                Clipboard.SetText(txtChatDisplay.SelectedText);
            }
        }

        private bool IsOwnMessage()
        {
            string selectedText = txtChatDisplay.SelectedText;
            return selectedText.Contains($"{_currentUsername}:");
        }

        private async Task EditSelectedMessage()
        {
            using (var dialog = new EditMessageDialog("Current message content"))
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    string newContent = dialog.NewContent;
                    AddSystemMessage("Message editing feature coming soon!");
                }
            }
        }

        private async Task DeleteSelectedMessage()
        {
            var result = MessageBox.Show(
                "Are you sure you want to delete this message?",
                "Delete Message",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                AddSystemMessage("Message deletion feature coming soon!");
            }
        }

        private async Task AddReactionToMessage(string emoji)
        {
            // TODO: Message ID bulma ve reaction ekleme
            AddSystemMessage($"Added reaction: {emoji}");
        }

        private async Task ClearAllMessages()
        {
            var result = MessageBox.Show(
                "Are you sure you want to clear all messages from database?",
                "Clear All",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                await DatabaseService.Instance.ClearAllMessagesAsync();
                txtChatDisplay.Clear();
                AddSystemMessage("All messages have been cleared");
            }
        }

        #endregion

        #region Button Handlers

        private async void btnSend_Click(object sender, EventArgs e)
        {
            await SendMessage();
        }

        private async void txtMessage_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                await SendMessage();
            }
        }

        private async Task SendMessage()
        {
            string message = txtMessage.Text.Trim();

            if (string.IsNullOrWhiteSpace(message))
                return;

            if (_signalRService.IsConnected)
            {
                bool sent = await _signalRService.SendMessageAsync(message);
                if (sent)
                {
                    int messageId = ++_messageIdCounter;
                    AppendMessage(_currentUsername, message, DateTime.Now, messageId, false);
                    txtMessage.Clear();
                    txtMessage.Focus();
                    SoundService.Instance.PlaySound(SoundEffect.MessageSent);
                }
                else
                {
                    MessageBox.Show("Failed to send message.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    SoundService.Instance.PlaySound(SoundEffect.Error);
                }
            }
            else
            {
                int messageId = ++_messageIdCounter;
                AppendMessage(_currentUsername, message, DateTime.Now, messageId, false);
                
                var dbMessage = new Models.Message
                {
                    Username = _currentUsername,
                    Content = message,
                    Timestamp = DateTime.Now,
                    IsEncrypted = false
                };
                await DatabaseService.Instance.SaveMessageAsync(dbMessage);
                
                txtMessage.Clear();
                txtMessage.Focus();
                AddSystemMessage("(Offline mode - message not sent to server)");
            }
        }

        private async void btnAttachFile_Click(object sender, EventArgs e)
        {
            using (var openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Select a file to send";
                openFileDialog.Filter = "All Files|*.*|Images|*.jpg;*.jpeg;*.png;*.gif;*.bmp|Documents|*.pdf;*.txt;*.docx;*.xlsx";
                openFileDialog.FilterIndex = 1;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    var fileMessage = await FileService.CreateFileMessageAsync(openFileDialog.FileName, _currentUsername);
                    
                    if (fileMessage != null)
                    {
                        if (_signalRService.IsConnected)
                        {
                            bool sent = await _signalRService.SendFileAsync(
                                fileMessage.FileName,
                                fileMessage.FileData,
                                fileMessage.FileType);

                            if (sent)
                            {
                                AddSystemMessage($"File sent: {fileMessage.FileName} ({FileService.FormatFileSize(fileMessage.FileSize)})");
                                SoundService.Instance.PlaySound(SoundEffect.Success);
                            }
                            else
                            {
                                MessageBox.Show("Failed to send file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                SoundService.Instance.PlaySound(SoundEffect.Error);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Cannot send files in offline mode.", "Offline", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
        }

        private void btnEmoji_Click(object sender, EventArgs e)
        {
            var emojiMenu = new ContextMenuStrip();
            
            foreach (var emoji in _commonEmojis)
            {
                var item = new ToolStripMenuItem(emoji);
                item.Click += (s, args) =>
                {
                    txtMessage.Text += emoji;
                    txtMessage.Focus();
                    txtMessage.SelectionStart = txtMessage.Text.Length;
                };
                emojiMenu.Items.Add(item);
            }

            emojiMenu.Show(btnEmoji, new Point(0, btnEmoji.Height));
        }

        private void btnToggleTheme_Click(object sender, EventArgs e)
        {
            ThemeManager.Instance.ToggleTheme();
            SoundService.Instance.PlaySound(SoundEffect.TypeSound);
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            var settingsMenu = new ContextMenuStrip();
            
            var notifItem = new ToolStripMenuItem("🔔 Notifications");
            notifItem.CheckOnClick = true;
            notifItem.Checked = NotificationService.Instance.NotificationsEnabled;
            notifItem.Click += (s, args) =>
            {
                NotificationService.Instance.NotificationsEnabled = notifItem.Checked;
            };
            settingsMenu.Items.Add(notifItem);
            
            var soundItem = new ToolStripMenuItem("🔊 Sound");
            soundItem.CheckOnClick = true;
            soundItem.Checked = SoundService.Instance.SoundEnabled;
            soundItem.Click += (s, args) =>
            {
                SoundService.Instance.SoundEnabled = soundItem.Checked;
                if (soundItem.Checked)
                {
                    SoundService.Instance.TestSound();
                }
            };
            settingsMenu.Items.Add(soundItem);
            
            settingsMenu.Items.Add("-");
            
            var darkModeItem = new ToolStripMenuItem("🌙 Dark Mode");
            darkModeItem.CheckOnClick = true;
            darkModeItem.Checked = ThemeManager.Instance.CurrentTheme == AppTheme.Dark;
            darkModeItem.Click += (s, args) =>
            {
                ThemeManager.Instance.CurrentTheme = darkModeItem.Checked ? AppTheme.Dark : AppTheme.Light;
            };
            settingsMenu.Items.Add(darkModeItem);

            settingsMenu.Items.Add("-");

            var keyboardItem = new ToolStripMenuItem("⌨️ Keyboard Shortcuts");
            keyboardItem.Click += (s, args) => ShowKeyboardShortcutsHelp();
            settingsMenu.Items.Add(keyboardItem);

            settingsMenu.Show(btnSettings, new Point(0, btnSettings.Height));
        }

        private async void btnDisconnect_Click(object sender, EventArgs e)
        {
            if (_signalRService.IsConnected)
            {
                await _signalRService.DisconnectAsync();
                UpdateStatus("Disconnected", Color.Red);
                AddSystemMessage("You have disconnected from the server");
            }
        }

        private void btnClearHistory_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to clear the chat history?",
                "Clear Chat",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                txtChatDisplay.Clear();
                AddSystemMessage("Chat history cleared (local display only)");
            }
        }

        #endregion

        #region Theme Management

        private void OnThemeChanged(AppTheme newTheme)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => OnThemeChanged(newTheme)));
                return;
            }

            ThemeManager.Instance.ApplyTheme(this);
            UpdateThemeButtonText();
        }

        private void UpdateThemeButtonText()
        {
            btnToggleTheme.Text = ThemeManager.Instance.CurrentTheme == AppTheme.Dark 
                ? "☀️ Light" 
                : "🌙 Dark";
        }

        #endregion

        #region Notifications

        private void ShowNotification(string title, string text, ToolTipIcon icon)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => ShowNotification(title, text, icon)));
                return;
            }

            if (!this.Focused)
            {
                notifyIcon.ShowBalloonTip(3000, title, text, icon);
            }
        }

        private void notifyIcon_BalloonTipClicked(object sender, EventArgs e)
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.Activate();
        }

        #endregion

        #region Helper Methods

        private void UpdateStatus(string message, Color color)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateStatus(message, color)));
                return;
            }

            lblStatus.Text = message;
            lblStatus.ForeColor = color;
        }

        #endregion

        #region Form Events

        private void txtMessage_TextChanged(object? sender, EventArgs e)
        {
            if (_signalRService.IsConnected && !string.IsNullOrWhiteSpace(txtMessage.Text))
            {
                _signalRService.StartTyping();
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            KeyboardShortcutService.Instance.ProcessKeyPress(e);
        }

        private async void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_signalRService.IsConnected)
            {
                await _signalRService.DisconnectAsync();
            }
            
            TypingIndicatorService.Instance.Dispose();
            DatabaseService.Instance.Dispose();
            notifyIcon.Visible = false;
            notifyIcon.Dispose();
        }

        #endregion
    }
}
