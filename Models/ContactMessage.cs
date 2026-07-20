using System.ComponentModel.DataAnnotations;

namespace ThinhCarWeb.Models
{
    public class ContactMessage
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = string.Empty;

        [StringLength(30)]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập nội dung")]
        [StringLength(3000)]
        public string Message { get; set; } = string.Empty;

        public bool IsRead { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Nếu khách gửi liên hệ trong lúc đã đăng nhập, lưu lại UserId để:
        // 1) khách xem lại được câu hỏi + câu trả lời trong "Tài khoản của tôi"
        // 2) hệ thống bắn được thông báo (mục 20) khi Admin trả lời.
        // Khách gửi liên hệ lúc chưa đăng nhập vẫn được (UserId = null), chỉ là sẽ không nhận thông báo trong app.
        public int? UserId { get; set; }
        public User? User { get; set; }

        [StringLength(3000)]
        public string? Reply { get; set; }

        public DateTime? RepliedAt { get; set; }
    }
}
