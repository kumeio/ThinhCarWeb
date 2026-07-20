using System.ComponentModel.DataAnnotations;

namespace ThinhCarWeb.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string PasswordSalt { get; set; } = string.Empty;

        // "Admin" hoặc "Customer"
        public string Role { get; set; } = "Customer";

        // Admin có thể khóa tài khoản khách hàng vi phạm; tài khoản bị khóa không đăng nhập được
        public bool IsLocked { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
