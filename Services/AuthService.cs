using Poot_Locker.Models;

namespace Poot_Locker.Services
{
    public class AuthService
    {
        private readonly DatabaseService _db;

        public User? CurrentUser { get; private set; }
        public bool IsAdmin => CurrentUser?.Role == "Admin";
        public bool IsLoggedIn => CurrentUser != null;

        public AuthService(DatabaseService db)
        {
            _db = db;
        }

        public async Task<(bool Success, string Message)> LoginAsync(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
                return (false, "Username is required.");

            if (string.IsNullOrWhiteSpace(password))
                return (false, "Password is required.");

            var user = await _db.GetUserByUsernameAsync(username);

            if (user == null)
                return (false, "Invalid username or password.");

            var hashedPassword = DatabaseService.HashPassword(password);
            if (user.PasswordHash != hashedPassword)
                return (false, "Invalid username or password.");

            CurrentUser = user;
            return (true, "Login successful!");
        }

        public async Task<(bool Success, string Message)> RegisterAsync(
            string username, string password, string confirmPassword, string email)
        {
            // Validate fields
            if (string.IsNullOrWhiteSpace(username))
                return (false, "Username is required.");

            if (username.Length < 3)
                return (false, "Username must be at least 3 characters.");

            if (string.IsNullOrWhiteSpace(password))
                return (false, "Password is required.");

            if (password.Length < 6)
                return (false, "Password must be at least 6 characters.");

            if (password != confirmPassword)
                return (false, "Passwords do not match.");

            if (string.IsNullOrWhiteSpace(email))
                return (false, "Email is required.");

            if (!email.Contains("@") || !email.Contains("."))
                return (false, "Please enter a valid email address.");

            // Check duplicate username
            var existing = await _db.GetUserByUsernameAsync(username);
            if (existing != null)
                return (false, "Username is already taken.");

            // Create user
            var user = new User
            {
                Username = username,
                Email = email,
                PasswordHash = DatabaseService.HashPassword(password),
                Role = "User",
                CreatedAt = DateTime.Now
            };

            await _db.SaveUserAsync(user);
            return (true, "Registration successful! Please log in.");
        }

        public void Logout()
        {
            CurrentUser = null;
        }
    }
}
