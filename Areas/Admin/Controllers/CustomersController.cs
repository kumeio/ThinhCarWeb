using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ThinhCarWeb.Services;

namespace ThinhCarWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CustomersController : Controller
    {
        private readonly UserService _userService;
        private readonly BookingService _bookingService;

        public CustomersController(UserService userService, BookingService bookingService)
        {
            _userService = userService;
            _bookingService = bookingService;
        }

        public IActionResult Index()
        {
            return View(_userService.GetCustomers());
        }

        // Xem chi tiết lịch sử đặt cọc / thuê xe / lái thử của 1 khách hàng cụ thể
        public IActionResult Detail(int id)
        {
            var customer = _userService.GetById(id);
            if (customer == null || customer.Role != "Customer") return NotFound();

            ViewBag.Bookings = _bookingService.GetByUserId(id);
            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleLock(int id)
        {
            var ok = _userService.ToggleLock(id);
            TempData["Success"] = ok ? "Đã cập nhật trạng thái tài khoản." : "Không tìm thấy khách hàng.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var ok = _userService.Delete(id);
            TempData["Success"] = ok ? "Đã xóa tài khoản khách hàng." : "Không tìm thấy khách hàng.";
            return RedirectToAction(nameof(Index));
        }
    }
}
