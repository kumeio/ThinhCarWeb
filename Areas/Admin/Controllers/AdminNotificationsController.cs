using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ThinhCarWeb.Services;

namespace ThinhCarWeb.Areas.Admin.Controllers
{
    // Chuông thông báo nội bộ hiển thị ở header của mọi trang Admin (xem _AdminLayout.cshtml).
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminNotificationsController : Controller
    {
        private readonly AdminNotificationService _adminNotificationService;

        public AdminNotificationsController(AdminNotificationService adminNotificationService)
        {
            _adminNotificationService = adminNotificationService;
        }

        // Bấm vào 1 thông báo trong chuông: đánh dấu đã đọc rồi chuyển tới trang xử lý liên quan.
        public IActionResult Go(int id)
        {
            var n = _adminNotificationService.GetById(id);
            _adminNotificationService.MarkAsRead(id);
            var target = string.IsNullOrWhiteSpace(n?.Link) ? "/Admin/Dashboard" : n!.Link;
            return Redirect(target!);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MarkAllRead(string? returnUrl)
        {
            _adminNotificationService.MarkAllAsRead();
            return Redirect(string.IsNullOrWhiteSpace(returnUrl) ? "/Admin/Dashboard" : returnUrl);
        }
    }
}
