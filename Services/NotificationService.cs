using Microsoft.EntityFrameworkCore;
using ThinhCarWeb.Data;
using ThinhCarWeb.Models;

namespace ThinhCarWeb.Services
{
    public class NotificationService
    {
        private readonly AppDbContext _db;
        private readonly EmailService _emailService;

        public NotificationService(AppDbContext db, EmailService emailService)
        {
            _db = db;
            _emailService = emailService;
        }

        // Tạo 1 thông báo mới cho đúng khách hàng (theo userId).
        public void Add(int userId, string title, string message, string type = "Booking", string? link = null)
        {
            _db.Notifications.Add(new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                Type = type,
                Link = link,
                IsRead = false,
                CreatedAt = DateTime.Now
            });
            _db.SaveChanges();

            // Gửi thêm qua Email nếu hệ thống đã cấu hình SMTP (mục 5: "Có thể qua Website / Email /
            // SMS nếu hệ thống có"). Chưa cấu hình thì EmailService tự bỏ qua, không ảnh hưởng gì.
            if (_emailService.IsConfigured)
            {
                var email = _db.Users.Where(u => u.Id == userId).Select(u => u.Email).FirstOrDefault();
                _emailService.SendAsync(email, title, message);
            }
        }

        // Dùng cho trang "Tài khoản của tôi" và chuông thông báo: chỉ trả về thông báo của
        // đúng khách hàng đang đăng nhập, không bao giờ lộ dữ liệu của người khác.
        public List<Notification> GetByUserId(int userId, int take = 50) =>
            _db.Notifications.Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Take(take)
                .ToList();

        public int UnreadCount(int userId) =>
            _db.Notifications.Count(n => n.UserId == userId && !n.IsRead);

        public Notification? GetByIdForUser(int id, int userId) =>
            _db.Notifications.FirstOrDefault(n => n.Id == id && n.UserId == userId);

        public bool MarkAsRead(int id, int userId)
        {
            var n = _db.Notifications.FirstOrDefault(x => x.Id == id && x.UserId == userId);
            if (n == null) return false;
            n.IsRead = true;
            _db.SaveChanges();
            return true;
        }

        public void MarkAllAsRead(int userId)
        {
            var list = _db.Notifications.Where(n => n.UserId == userId && !n.IsRead).ToList();
            foreach (var n in list) n.IsRead = true;
            _db.SaveChanges();
        }
    }
}
