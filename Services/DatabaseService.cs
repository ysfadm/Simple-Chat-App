using Microsoft.EntityFrameworkCore;
using Simple_Chat_App.Data;
using Simple_Chat_App.Models;

namespace Simple_Chat_App.Services
{
    public class DatabaseService
    {
        private static DatabaseService? _instance;
        private readonly ChatDbContext _context;

        private DatabaseService()
        {
            _context = new ChatDbContext();
            InitializeDatabase();
        }

        public static DatabaseService Instance
        {
            get
            {
                _instance ??= new DatabaseService();
                return _instance;
            }
        }

        private void InitializeDatabase()
        {
            try
            {
                // Veritabanını oluştur (eğer yoksa)
                _context.Database.EnsureCreated();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database initialization error: {ex.Message}");
            }
        }

        #region User Operations

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<bool> AddUserAsync(User user)
        {
            try
            {
                var existingUser = await GetUserByUsernameAsync(user.Username);
                if (existingUser != null)
                    return false;

                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            try
            {
                _context.Users.Update(user);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.Users.ToListAsync();
        }

        #endregion

        #region Message Operations

        public async Task<bool> SaveMessageAsync(Models.Message message)
        {
            try
            {
                _context.Messages.Add(message);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<Models.Message>> GetRecentMessagesAsync(int count = 50)
        {
            return await _context.Messages
                .OrderByDescending(m => m.Timestamp)
                .Take(count)
                .OrderBy(m => m.Timestamp)
                .ToListAsync();
        }

        public async Task<List<Models.Message>> GetMessagesByUserAsync(string username)
        {
            return await _context.Messages
                .Where(m => m.Username == username)
                .OrderBy(m => m.Timestamp)
                .ToListAsync();
        }

        public async Task<bool> DeleteMessageAsync(int messageId)
        {
            try
            {
                var message = await _context.Messages.FindAsync(messageId);
                if (message == null)
                    return false;

                _context.Messages.Remove(message);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateMessageAsync(Models.Message message)
        {
            try
            {
                _context.Messages.Update(message);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ClearAllMessagesAsync()
        {
            try
            {
                _context.Messages.RemoveRange(_context.Messages);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region File Message Operations

        public async Task<bool> SaveFileMessageAsync(FileMessage fileMessage)
        {
            try
            {
                _context.FileMessages.Add(fileMessage);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<FileMessage>> GetRecentFileMessagesAsync(int count = 20)
        {
            return await _context.FileMessages
                .OrderByDescending(f => f.Timestamp)
                .Take(count)
                .OrderBy(f => f.Timestamp)
                .ToListAsync();
        }

        public async Task<FileMessage?> GetFileMessageByIdAsync(int id)
        {
            return await _context.FileMessages.FindAsync(id);
        }

        #endregion

        #region Statistics

        public async Task<int> GetTotalMessagesCountAsync()
        {
            return await _context.Messages.CountAsync();
        }

        public async Task<int> GetTotalUsersCountAsync()
        {
            return await _context.Users.CountAsync();
        }

        public async Task<int> GetTotalFilesCountAsync()
        {
            return await _context.FileMessages.CountAsync();
        }

        #endregion

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
