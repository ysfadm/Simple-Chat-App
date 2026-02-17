using Microsoft.AspNetCore.SignalR.Client;
using Simple_Chat_App.Models;

namespace Simple_Chat_App.Services
{
    public class SignalRService
    {
        private HubConnection? _connection;
        private readonly string _serverUrl = "http://localhost:5000/chathub";
        public string CurrentUsername { get; private set; } = string.Empty;
        private System.Threading.Timer? _typingTimer;

        // Events
        public event Action<string, string, DateTime, int>? MessageReceived;
        public event Action<int, string>? MessageEdited;
        public event Action<int>? MessageDeleted;
        public event Action<string, string, byte[], string, DateTime>? FileReceived;
        public event Action<string>? UserJoined;
        public event Action<string>? UserLeft;
        public event Action<List<string>>? UsersListUpdated;
        public event Action<string>? UserTyping;
        public event Action<string>? UserStoppedTyping;
        public event Action<int, string, string>? ReactionAdded;
        public event Action<int, string, string>? ReactionRemoved;
        public event Action? Connected;
        public event Action? Disconnected;

        public bool IsConnected => _connection?.State == HubConnectionState.Connected;

        public async Task<bool> ConnectAsync(string username)
        {
            try
            {
                CurrentUsername = username;

                _connection = new HubConnectionBuilder()
                    .WithUrl(_serverUrl)
                    .WithAutomaticReconnect()
                    .Build();

                // Mesaj alma
                _connection.On<string, string, DateTime, int>("ReceiveMessage", (user, message, timestamp, messageId) =>
                {
                    string decryptedMessage = EncryptionService.Decrypt(message);
                    MessageHistoryService.AddMessage(user, decryptedMessage, true);
                    MessageReceived?.Invoke(user, decryptedMessage, timestamp, messageId);
                });

                // Mesaj düzenleme
                _connection.On<int, string>("MessageEdited", (messageId, newContent) =>
                {
                    string decryptedMessage = EncryptionService.Decrypt(newContent);
                    MessageEdited?.Invoke(messageId, decryptedMessage);
                });

                // Mesaj silme
                _connection.On<int>("MessageDeleted", (messageId) =>
                {
                    MessageDeleted?.Invoke(messageId);
                });

                // Dosya alma
                _connection.On<string, string, byte[], string, DateTime>("ReceiveFile", 
                    (user, fileName, fileData, fileType, timestamp) =>
                {
                    FileReceived?.Invoke(user, fileName, fileData, fileType, timestamp);
                });

                // Yazıyor bildirimi
                _connection.On<string>("UserTyping", (user) =>
                {
                    UserTyping?.Invoke(user);
                });

                _connection.On<string>("UserStoppedTyping", (user) =>
                {
                    UserStoppedTyping?.Invoke(user);
                });

                // Reaksiyon ekleme
                _connection.On<int, string, string>("ReactionAdded", (messageId, emoji, user) =>
                {
                    ReactionAdded?.Invoke(messageId, emoji, user);
                });

                // Reaksiyon kaldırma
                _connection.On<int, string, string>("ReactionRemoved", (messageId, emoji, user) =>
                {
                    ReactionRemoved?.Invoke(messageId, emoji, user);
                });

                // Kullanıcı event'leri
                _connection.On<string>("UserJoined", (user) =>
                {
                    UserJoined?.Invoke(user);
                });

                _connection.On<string>("UserLeft", (user) =>
                {
                    UserLeft?.Invoke(user);
                });

                _connection.On<List<string>>("UpdateUsersList", (users) =>
                {
                    UsersListUpdated?.Invoke(users);
                });

                // Bağlantı event'leri
                _connection.Closed += async (error) =>
                {
                    Disconnected?.Invoke();
                    await Task.Delay(new Random().Next(0, 5) * 1000);
                };

                _connection.Reconnected += async (connectionId) =>
                {
                    Connected?.Invoke();
                    await Task.CompletedTask;
                };

                await _connection.StartAsync();
                await _connection.InvokeAsync("JoinChat", username);
                Connected?.Invoke();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        #region Message Methods

        public async Task<bool> SendMessageAsync(string message)
        {
            if (_connection == null || !IsConnected)
                return false;

            try
            {
                string encryptedMessage = EncryptionService.Encrypt(message);
                await _connection.InvokeAsync("SendMessage", CurrentUsername, encryptedMessage);
                
                var dbMessage = new Models.Message
                {
                    Username = CurrentUsername,
                    Content = message,
                    Timestamp = DateTime.Now,
                    IsEncrypted = false
                };
                await DatabaseService.Instance.SaveMessageAsync(dbMessage);
                
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> EditMessageAsync(int messageId, string newContent)
        {
            if (_connection == null || !IsConnected)
                return false;

            try
            {
                string encryptedMessage = EncryptionService.Encrypt(newContent);
                await _connection.InvokeAsync("EditMessage", messageId, encryptedMessage);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteMessageAsync(int messageId)
        {
            if (_connection == null || !IsConnected)
                return false;

            try
            {
                await _connection.InvokeAsync("DeleteMessage", messageId);
                return true;
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region Typing Indicator

        public async Task SendTypingIndicatorAsync()
        {
            if (_connection == null || !IsConnected)
                return;

            try
            {
                await _connection.InvokeAsync("UserTyping", CurrentUsername);
            }
            catch { }
        }

        public async Task SendStoppedTypingAsync()
        {
            if (_connection == null || !IsConnected)
                return;

            try
            {
                await _connection.InvokeAsync("UserStoppedTyping", CurrentUsername);
            }
            catch { }
        }

        public void StartTyping()
        {
            // Timer ile otomatik "stopped typing" gönder
            _typingTimer?.Dispose();
            _typingTimer = new System.Threading.Timer(async _ =>
            {
                await SendStoppedTypingAsync();
            }, null, 3000, Timeout.Infinite);

            _ = SendTypingIndicatorAsync();
        }

        #endregion

        #region Reactions

        public async Task<bool> AddReactionAsync(int messageId, string emoji)
        {
            if (_connection == null || !IsConnected)
                return false;

            try
            {
                await _connection.InvokeAsync("AddReaction", messageId, emoji, CurrentUsername);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> RemoveReactionAsync(int messageId, string emoji)
        {
            if (_connection == null || !IsConnected)
                return false;

            try
            {
                await _connection.InvokeAsync("RemoveReaction", messageId, emoji, CurrentUsername);
                return true;
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region File Methods

        public async Task<bool> SendFileAsync(string fileName, byte[] fileData, string fileType)
        {
            if (_connection == null || !IsConnected)
                return false;

            try
            {
                await _connection.InvokeAsync("SendFile", CurrentUsername, fileName, fileData, fileType);
                
                var fileMessage = new FileMessage
                {
                    Username = CurrentUsername,
                    FileName = fileName,
                    FileType = fileType,
                    FileData = fileData,
                    FileSize = fileData.Length,
                    Timestamp = DateTime.Now,
                    IsImage = FileService.IsImageFile(fileName)
                };
                await DatabaseService.Instance.SaveFileMessageAsync(fileMessage);
                
                return true;
            }
            catch
            {
                return false;
            }
        }

        #endregion

        public async Task DisconnectAsync()
        {
            _typingTimer?.Dispose();
            
            if (_connection != null)
            {
                try
                {
                    await _connection.InvokeAsync("LeaveChat", CurrentUsername);
                    await _connection.StopAsync();
                    await _connection.DisposeAsync();
                }
                catch { }
            }
        }
    }
}
