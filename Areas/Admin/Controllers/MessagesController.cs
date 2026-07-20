using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ThinhCarWeb.Services;

namespace ThinhCarWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class MessagesController : Controller
    {
        private readonly ContactService _contactService;
        private readonly NotificationService _notificationService;

        public MessagesController(ContactService contactService, NotificationService notificationService)
        {
            _contactService = contactService;
            _notificationService = notificationService;
        }

        public IActionResult Index()
        {
            return View(_contactService.GetAll());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MarkRead(int id)
        {
            _contactService.MarkRead(id);
            return RedirectToAction(nameof(Index));
        }

        // Mục 20: Admin trả lời 1 câu hỏi/thắc mắc của khách hàng.
        // Nếu tin nhắn đó gắn với 1 tài khoản (khách gửi lúc đã đăng nhập), tự động bắn
        // thông báo cho đúng khách hàng đó ngay khi lưu câu trả lời.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Reply(int id, string replyText)
        {
            if (string.IsNullOrWhiteSpace(replyText))
            {
                TempData["Error"] = "Vui lòng nhập nội dung trả lời.";
                return RedirectToAction(nameof(Index));
            }

            var msg = _contactService.Reply(id, replyText.Trim());
            if (msg == null)
            {
                TempData["Error"] = "Không tìm thấy liên hệ này.";
                return RedirectToAction(nameof(Index));
            }

            if (msg.UserId.HasValue)
            {
                _notificationService.Add(
                    userId: msg.UserId.Value,
                    title: "Câu hỏi của bạn đã được trả lời",
                    message: $"THINHCAR đã phản hồi thắc mắc bạn gửi ngày {msg.CreatedAt:dd/MM/yyyy}.",
                    type: "Message",
                    link: "/Dashboard#messages"
                );
            }

            TempData["Success"] = "Đã gửi câu trả lời cho khách hàng.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            _contactService.Delete(id);
            TempData["Success"] = "Đã xóa liên hệ.";
            return RedirectToAction(nameof(Index));
        }
    }
}
