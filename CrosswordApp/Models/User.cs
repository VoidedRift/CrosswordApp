using CrosswordApp.Enums;

namespace CrosswordApp.Models
{
    public class User
    {
        public string Username { get; set; } = string.Empty;

        // Passwords are stored as Base64-encoded hashes and salts because simple.
        public string PasswordHash { get; set; } = string.Empty;
        public string Salt { get; set; } = string.Empty;

        public Role Role { get; set; } = Role.Player;

        public User()
        {
        }

        public User(
            string username,
            string passwordHash,
            string salt,
            Role role)
        {
            Username = username;
            PasswordHash = passwordHash;
            Salt = salt;
            Role = role;
        }
    }
}
