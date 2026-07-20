using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ThinhCarWeb.Models;
using ThinhCarWeb.Services;

namespace ThinhCarWeb.Controllers
{
    // Trang "Tài khoản của tôi" dành cho khách hàng đã đăng nhập.
    // [Authorize] đảm bảo phải đăng nhập mới xem được; dữ liệu luôn lọc theo đúng UserId
    // của người đang đăng nhập (đọc từ Claims), nên khách A không bao giờ thấy được dữ liệu của khách B.
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly BookingService _bookingService;
        private readonly UsedCarService _usedCarService;
        private readonly NotificationService _notificationService;
        private readonly ContactService _contactService;

        public DashboardController(
            BookingService bookingService,
            UsedCarService usedCarService,
            NotificationService notificationService,
            ContactService contactService)
        {
            _bookingService = bookingService;
            _usedCarService = usedCarService;
            _notificationService = notificationService;
            _contactService = contactService;
        }

        public IActionResult Index()
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Challenge();

            var all = _bookingService.GetByUserId(userId.Value);

            var vm = new CustomerDashboardViewModel
            {
                Orders = all.Where(b => b.Type == "Purchase").ToList(),
                Rentals = all.Where(b => b.Type == "Rent").ToList(),
                TestDrives = all.Where(b => b.Type == "TestDrive").ToList(),
                // Khách xem lại tin xe cũ mình đã đăng (chưa duyệt / đang deal giá / đã xác nhận / thất bại).
                // GetByUserId đã lọc đúng theo userId nên khách A không thấy được tin của khách B.
                MyUsedCarListings = _usedCarService.GetByUserId(userId.Value),
                // Danh sách thông báo của riêng khách hàng này.
                Notifications = _notificationService.GetByUserId(userId.Value),
                // Câu hỏi/thắc mắc khách đã gửi (lúc đăng nhập) + câu trả lời từ Admin nếu có.
                MyMessages = _contactService.GetByUserId(userId.Value)
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MarkAllNotificationsRead()
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Challenge();

            _notificationService.MarkAllAsRead(userId.Value);
            return RedirectToAction(nameof(Index));
        }

        // Bấm vào 1 thông báo: đánh dấu đã đọc rồi chuyển tới trang liên quan.
        public IActionResult GoToNotification(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Challenge();

            var n = _notificationService.GetByIdForUser(id, userId.Value);
            if (n == null) return RedirectToAction(nameof(Index));

            _notificationService.MarkAsRead(id, userId.Value);
            return Redirect(string.IsNullOrWhiteSpace(n.Link) ? Url.Action(nameof(Index))! : n.Link);
        }

        // Khách phản hồi đề nghị giá (Đăng bán xe cũ): action = "Accept" | "Reject" | "Counter".
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RespondUsedCarOffer(int id, string action, decimal? counterPrice, string? note)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Challenge();

            var ok = _usedCarService.CustomerRespond(id, userId.Value, action, counterPrice, note);
            TempData["Success"] = ok
                ? "Đã ghi nhận phản hồi của bạn."
                : "Không thể ghi nhận phản hồi — tin đăng này hiện không có đề xuất nào đang chờ.";
            return Redirect(Url.Action(nameof(Index)) + "#usedcars");
        }

        private int? GetCurrentUserId()
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(idClaim, out var id) ? id : null;
        }
    }

    public class CustomerDashboardViewModel
    {
        public List<Booking> Orders { get; set; } = new();
        public List<Booking> Rentals { get; set; } = new();
        public List<Booking> TestDrives { get; set; } = new();
        public List<UsedCarListing> MyUsedCarListings { get; set; } = new();
        public List<Notification> Notifications { get; set; } = new();
        public List<ContactMessage> MyMessages { get; set; } = new();
    }
}
