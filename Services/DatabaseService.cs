using SQLite;
using Poot_Locker.Models;
using System.Security.Cryptography;
using System.Text;

namespace Poot_Locker.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database = null!;
        private readonly string _dbPath;

        public DatabaseService()
        {
            _dbPath = Path.Combine(FileSystem.AppDataDirectory, "pootlocker.db3");
        }

        public async Task InitializeAsync()
        {
            if (_database != null)
                return;

            _database = new SQLiteAsyncConnection(_dbPath);
            await _database.CreateTableAsync<User>();
            await _database.CreateTableAsync<Product>();

            // Seed default admin
            var adminExists = await _database.Table<User>()
                .Where(u => u.Username == "admin")
                .FirstOrDefaultAsync();

            if (adminExists == null)
            {
                var admin = new User
                {
                    Username = "admin",
                    Email = "admin@pootlocker.com",
                    PasswordHash = HashPassword("admin123"),
                    Role = "Admin",
                    CreatedAt = DateTime.Now
                };
                await _database.InsertAsync(admin);
            }
        }

        // ===== PASSWORD HASHING =====
        public static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        // ===== USER OPERATIONS =====
        public async Task<List<User>> GetActiveUsersAsync()
        {
            await InitializeAsync();
            return await _database.Table<User>()
                .Where(u => !u.IsDeleted)
                .ToListAsync();
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            await InitializeAsync();
            return await _database.Table<User>().ToListAsync();
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            await InitializeAsync();
            return await _database.Table<User>()
                .Where(u => u.Username == username && !u.IsDeleted)
                .FirstOrDefaultAsync();
        }

        public async Task<int> SaveUserAsync(User user)
        {
            await InitializeAsync();
            if (user.Id != 0)
                return await _database.UpdateAsync(user);
            else
                return await _database.InsertAsync(user);
        }

        public async Task<int> SoftDeleteUserAsync(User user)
        {
            await InitializeAsync();
            user.IsDeleted = true;
            return await _database.UpdateAsync(user);
        }

        public async Task<int> HardDeleteUserAsync(User user)
        {
            await InitializeAsync();
            return await _database.DeleteAsync(user);
        }

        // ===== PRODUCT OPERATIONS =====
        public async Task<List<Product>> GetActiveProductsAsync()
        {
            await InitializeAsync();
            return await _database.Table<Product>()
                .Where(p => !p.IsDeleted)
                .ToListAsync();
        }

        public async Task<List<Product>> GetAllProductsIncludingDeletedAsync()
        {
            await InitializeAsync();
            return await _database.Table<Product>().ToListAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            await InitializeAsync();
            return await _database.Table<Product>()
                .Where(p => p.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<int> SaveProductAsync(Product product)
        {
            await InitializeAsync();
            if (product.Id != 0)
            {
                product.UpdatedAt = DateTime.Now;
                return await _database.UpdateAsync(product);
            }
            else
            {
                product.CreatedAt = DateTime.Now;
                product.UpdatedAt = DateTime.Now;
                return await _database.InsertAsync(product);
            }
        }

        public async Task<int> SoftDeleteProductAsync(Product product)
        {
            await InitializeAsync();
            product.IsDeleted = true;
            product.UpdatedAt = DateTime.Now;
            return await _database.UpdateAsync(product);
        }

        public async Task<int> RestoreProductAsync(Product product)
        {
            await InitializeAsync();
            product.IsDeleted = false;
            product.UpdatedAt = DateTime.Now;
            return await _database.UpdateAsync(product);
        }

        public async Task<int> HardDeleteProductAsync(Product product)
        {
            await InitializeAsync();
            return await _database.DeleteAsync(product);
        }
    }
}
