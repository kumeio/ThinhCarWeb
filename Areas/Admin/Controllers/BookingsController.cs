using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ThinhCarWeb.Services;

namespace ThinhCarWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class BookingsController : Controller
    {
        private readonly BookingService _bookingService;
        private readonly NotificationService _notificationService;

        public BookingsController(BookingService bookingService, NotificationService notificationService)
        {
            _bookingService = bookingService;
            _notificationService = notificationService;
        }

        public IActionResult Index()
        {
            return View(_bookingService.GetAll());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(int id, string status)
        {
            var booking = _bookingService.UpdateStatus(id, status);

            // Mục 18: báo cho khách hàng ngay khi đơn (thuê / mua / lái thử) đổi trạng thái,
            // miễn là đơn đó gắn với 1 tài khoản khách hàng đã đăng nhập lúc đặt.
            if (booking != null && booking.UserId.HasValue)
            {
                var carName = booking.Product?.Name ?? "xe";
                var title = booking.Type switch
                {
                    "Rent" => "Cập nhật đơn thuê xe",
                    "Purchase" => "Cập nhật đơn đặt cọc mua xe",
                    _ => "Cập nhật lịch lái thử"
                };
                var message = $"Đơn #{booking.Id} ({carName}) vừa được cập nhật trạng thái: {booking.StatusLabel}.";

                _notificationService.Add(
                    booking.UserId.Value,
                    title,
                    message,
                    type: "Booking",
                    link: "/Dashboard");
            }

            TempData["Success"] = "Đã cập nhật trạng thái.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            _bookingService.Delete(id);
            TempData["Success"] = "Đã xóa yêu cầu.";
            return RedirectToAction(nameof(Index));
        }
    }
}
