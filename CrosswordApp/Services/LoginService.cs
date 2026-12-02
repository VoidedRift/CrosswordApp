using CrosswordApp.Enums;
using CrosswordApp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Security.Cryptography;

// Use this link for salt https://medium.com/@mehanix/lets-talk-security-salted-password-hashing-in-c-5460be5c3aae
// Heavy WIP

// So, LoginService is THE class responsible for the user authentication and account management.
// Its going to handle user registration, login validation, and role management. The class also persists user data in a JSON file, making it easy to manage users across application restarts.
// Its going ton use PBKDF2 hasing with these unique salts. This is used to protect user credentials. Bascialy ported from my NEA. 
namespace CrosswordApp.Services
{
    // LoginService handles registration, authentication, roles, and user persistence.
    // PBKDF2 hashing and unique salts protect the stored credentials.
    public class LoginService
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Pbkdf2Iterations = 100_000;

        private readonly string _usersPath;
        private List<User> _users = new();

        public bool UsersLoaded { get; private set; }
        public Role CurrentRole { get; private set; } = Role.LoggedOut;
        public string? CurrentUser { get; private set; }

        public LoginService()
        {
            // It took me... too long to find AppContext.BaseDirectory.
            _usersPath = Path.Combine(AppContext.BaseDirectory, "users.json");

            TryLoadUsersFromFile();

            if (!_users.Any())
            {
                // Safe sample accounts, defo hashed immediately.
                Register("player1", "player1", Role.Player, out _);
                Register("admin1", "admin1", Role.Admin, out _);
            }
        }

        private void TryLoadUsersFromFile()
        {
            try
            {
                if (!File.Exists(_usersPath))
                {
                    UsersLoaded = false;
                    return;
                }

                var json = File.ReadAllText(_usersPath);

                if (string.IsNullOrWhiteSpace(json))
                {
                    UsersLoaded = false;
                    return;
                }

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var loadedUsers = JsonSerializer.Deserialize<List<User>>(json, options);

                if (loadedUsers == null)
                {
                    UsersLoaded = false;
                    return;
                }

                _users = loadedUsers;
                UsersLoaded = true;
            }
            catch
            {
                // Quick error handling for peace of mind.
                UsersLoaded = false;
            }
        }

        private void SaveUsersToFile()
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                var json = JsonSerializer.Serialize(_users, options);
                File.WriteAllText(_usersPath, json);

                UsersLoaded = true;
            }
            catch
            {
                // Ignore write errors forever lol.
            }
        }

        public bool Register(string username, string password, Role role, out string error)
        {
            error = string.Empty;
            username = (username ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(username))
            {
                error = "Username cannot be empty.";
                return false;
            }

            if (string.IsNullOrEmpty(password))
            {
                error = "Password cannot be empty.";
                return false;
            }

            bool usernameExists = _users.Any(user =>
                string.Equals(user.Username, username, StringComparison.OrdinalIgnoreCase));

            if (usernameExists)
            {
                error = "Username already exists.";
                return false;
            }

            // A unique salt prevents identical passwords from creating identical hashes.
            var salt = GenerateSalt();
            var passwordHash = HashPassword(password, salt);

            var user = new User(
                username,
                Convert.ToBase64String(passwordHash),
                Convert.ToBase64String(salt),
                role);

            _users.Add(user);
            SaveUsersToFile();

            return true;
        }

        public bool ValidateUser(string username, string password, out Role role)
        {
            role = Role.LoggedOut;

            var user = _users.FirstOrDefault(existingUser =>
                string.Equals(
                    existingUser.Username,
                    username,
                    StringComparison.OrdinalIgnoreCase));

            if (user == null)
            {
                return false;
            }

            var salt = Convert.FromBase64String(user.Salt);
            var expectedHash = Convert.FromBase64String(user.PasswordHash);

            if (!VerifyPassword(password, salt, expectedHash))
            {
                return false;
            }

            // Successful login. Role and user are set from the JSON data.
            role = user.Role;
            CurrentRole = role;
            CurrentUser = user.Username;

            return true;
        }

        public void Logout()
        {
            // Reset the authentication information.
            CurrentRole = Role.LoggedOut;
            CurrentUser = null;
        }

        #region PBKDF2 helpers

        private static byte[] GenerateSalt()
        {
            using var randomNumberGenerator = RandomNumberGenerator.Create();
            var salt = new byte[SaltSize];

            randomNumberGenerator.GetBytes(salt);
            return salt;
        }

        private static byte[] HashPassword(string password, byte[] salt)
        {
            // Hashing is one-way, so the original password cannot be recovered.
            using var pbkdf2 = new Rfc2898DeriveBytes(
                password,
                salt,
                Pbkdf2Iterations,
                HashAlgorithmName.SHA256);

            return pbkdf2.GetBytes(HashSize);
        }

        private static bool VerifyPassword(
            string password,
            byte[] salt,
            byte[] expectedHash)
        {
            var passwordHash = HashPassword(password, salt);

            // Constant-time comparison.
            return CryptographicOperations.FixedTimeEquals(
                passwordHash,
                expectedHash);
        }

        #endregion
    }
}