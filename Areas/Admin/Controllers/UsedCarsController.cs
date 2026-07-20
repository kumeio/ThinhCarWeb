using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ThinhCarWeb.Services;

namespace ThinhCarWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UsedCarsController : Controller
    {
        private readonly UsedCarService _usedCarService;

        public UsedCarsController(UsedCarService usedCarService)
        {
            _usedCarService = usedCarService;
        }

        public IActionResult Index()
        {
            return View(_usedCarService.GetAll());
        }

        // Admin đề xuất giá mua lại (nhập thẳng giá hoặc tăng % so với giá khách mong muốn) -> gửi
        // thông báo cho khách để họ Đồng ý / Từ chối / Trả giá lại.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Offer(int id, decimal? price, decimal? percent, string? note)
        {
            var ok = _usedCarService.AdminOffer(id, price, percent, note);
            TempData["Success"] = ok
                ? "Đã gửi đề xuất giá cho khách. Khách sẽ nhận được thông báo để phản hồi."
                : "Không thể gửi đề xuất — vui lòng nhập giá hoặc %.";
            return RedirectToAction(nameof(Index));
        }

        // Admin đồng ý với mức giá khách vừa trả lại (chốt giao dịch).
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AcceptCustomerOffer(int id, string? note)
        {
            var ok = _usedCarService.AdminAcceptCustomerOffer(id, note);
            TempData["Success"] = ok
                ? "Đã xác nhận giao dịch. Xe đã được đưa sang Quản lý sản phẩm (trạng thái Ẩn) để chỉnh sửa trước khi đăng."
                : "Không thể xác nhận — tin đăng này hiện không có đề xuất nào từ khách đang chờ.";
            return RedirectToAction(nameof(Index));
        }

        // Admin từ chối / kết thúc deal (dùng cho cả lúc mới gửi lẫn giữa lúc đang deal giá).
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Reject(int id, string? reason)
        {
            var ok = _usedCarService.AdminReject(id, reason);
            TempData["Success"] = ok ? "Đã từ chối / kết thúc deal." : "Không tìm thấy tin đăng.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var ok = _usedCarService.Delete(id);
            TempData["Success"] = ok ? "Đã xóa tin đăng." : "Không tìm thấy tin đăng.";
            return RedirectToAction(nameof(Index));
        }
    }
}
