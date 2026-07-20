using System.Security.Cryptography;
using ThinhCarWeb.Data;
using ThinhCarWeb.Models;

namespace ThinhCarWeb.Services
{
    public class UserService
    {
        private readonly AppDbContext _db;

        public UserService(AppDbContext db)
        {
            _db = db;
        }

        public List<User> GetAll() => _db.Users.OrderByDescending(u => u.CreatedAt).ToList();

        // Chỉ lấy tài khoản khách hàng (không gồm Admin) để hiển thị ở trang quản lý khách hàng
        public List<User> GetCustomers() =>
            _db.Users.Where(u => u.Role == "Customer").OrderByDescending(u => u.CreatedAt).ToList();

        public User? GetById(int id) => _db.Users.FirstOrDefault(u => u.Id == id);

        public User? GetByEmail(string email) =>
            _db.Users.FirstOrDefault(u => u.Email.ToLower() == email.ToLower());

        public bool ToggleLock(int id)
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == id && u.Role == "Customer");
            if (user == null) return false;
            user.IsLocked = !user.IsLocked;
            _db.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == id && u.Role == "Customer");
            if (user == null) return false;
            _db.Users.Remove(user);
            _db.SaveChanges();
            return true;
        }

        public User? Validate(string email, string password)
        {
            var user = GetByEmail(email);
            if (user == null) return null;
            return VerifyPassword(user, password) ? user : null;
        }

        public (bool success, string? error) Register(string fullName, string email, string password)
        {
            if (GetByEmail(email) != null)
                return (false, "Email này đã được đăng ký.");

            var user = new User
            {
                FullName = fullName,
                Email = email,
                Role = "Customer",
                CreatedAt = DateTime.Now
            };
            SetPassword(user, password);
            _db.Users.Add(user);
            _db.SaveChanges();
            return (true, null);
        }

        private static void SetPassword(User user, string password)
        {
            var saltBytes = RandomNumberGenerator.GetBytes(16);
            user.PasswordSalt = Convert.ToBase64String(saltBytes);
            user.PasswordHash = Hash(password, saltBytes);
        }

        private static bool VerifyPassword(User user, string password)
        {
            var saltBytes = Convert.FromBase64String(user.PasswordSalt);
            var hash = Hash(password, saltBytes);
            return hash == user.PasswordHash;
        }

        private static string Hash(string password, byte[] salt)
        {
            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256);
            return Convert.ToBase64String(pbkdf2.GetBytes(32));
        }
    }
}
