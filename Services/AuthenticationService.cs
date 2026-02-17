using Simple_Chat_App.Models;

namespace Simple_Chat_App.Services
{
    public class AuthenticationService
    {
        private static readonly Dictionary<string, string> Users = new Dictionary<string, string>();

        public static bool Register(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return false;

            if (Users.ContainsKey(username))
                return false;

            string hashedPassword = EncryptionService.HashPassword(password);
            Users[username] = hashedPassword;
            return true;
        }

        public static bool Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return false;

            if (!Users.ContainsKey(username))
            {
                // Auto-register for simplicity
                return Register(username, password);
            }

            string hashedPassword = EncryptionService.HashPassword(password);
            return Users[username] == hashedPassword;
        }

        public static bool UserExists(string username)
        {
            return Users.ContainsKey(username);
        }
    }
}
