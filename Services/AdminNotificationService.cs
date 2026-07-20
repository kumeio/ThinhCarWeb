using Microsoft.EntityFrameworkCore;
using ThinhCarWeb.Data;
using ThinhCarWeb.Models;

namespace ThinhCarWeb.Services
{
    // Hộp thư thông báo nội bộ cho Admin/showroom (xem ghi chú trong Models/AdminNotification.cs).
    public class AdminNotificationService
    {
        private readonly AppDbContext _db;
        private readonly EmailService _emailService;
        private readonly IConfiguration _config;

        public AdminNotificationService(AppDbContext db, EmailService emailService, IConfiguration config)
        {
            _db = db;
            _emailService = emailService;
            _config = config;
        }

        public void Add(string title, string message, string type = "UsedCar", string? link = null)
        {
            _db.AdminNotifications.Add(new AdminNotification
            {
                Title = title,
                Message = message,
                Type = type,
                Link = link,
                IsRead = false,
                CreatedAt = DateTime.Now
            });
            _db.SaveChanges();

            // Gửi thêm qua Email cho showroom nếu đã cấu hình "Smtp" + "Smtp:AdminEmail" trong
            // appsettings (mục 5: "Có thể qua Website / Email / SMS nếu hệ thống có"). Nếu chưa cấu
            // hình thì EmailService tự bỏ qua êm re, không ảnh hưởng tới luồng xử lý deal giá chính.
            var adminEmail = _config["Smtp:AdminEmail"];
            if (!string.IsNullOrWhiteSpace(adminEmail))
            {
                _emailService.SendAsync(adminEmail, title, message);
            }
        }

        public List<AdminNotification> GetRecent(int take = 20) =>
            _db.AdminNotifications.OrderByDescending(n => n.CreatedAt).Take(take).ToList();

        public int UnreadCount() =>
            _db.AdminNotifications.Count(n => !n.IsRead);

        public AdminNotification? GetById(int id) =>
            _db.AdminNotifications.FirstOrDefault(n => n.Id == id);

        public bool MarkAsRead(int id)
        {
            var n = _db.AdminNotifications.FirstOrDefault(x => x.Id == id);
            if (n == null) return false;
            n.IsRead = true;
            _db.SaveChanges();
            return true;
        }

        public void MarkAllAsRead()
        {
            var list = _db.AdminNotifications.Where(n => !n.IsRead).ToList();
            foreach (var n in list) n.IsRead = true;
            _db.SaveChanges();
        }
    }
}
