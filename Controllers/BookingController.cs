using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using ThinhCarWeb.Models;
using ThinhCarWeb.Services;

namespace ThinhCarWeb.Controllers
{
    public class BookingController : Controller
    {
        private readonly BookingService _bookingService;
        private readonly ProductService _productService;

        public BookingController(BookingService bookingService, ProductService productService)
        {
            _bookingService = bookingService;
            _productService = productService;
        }

        // Đặt lịch lái thử, đặt cọc mua xe, hoặc yêu cầu thuê xe — gửi từ form trên trang chi tiết xe
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Booking model)
        {
            var product = _productService.GetById(model.ProductId);
            if (product == null) return NotFound();

            ModelState.Remove(nameof(Booking.Status));
            ModelState.Remove(nameof(Booking.UserId));
            if (model.Type != "Rent")
            {
                model.RentStartDate = null;
                model.RentEndDate = null;
            }

            if (!ModelState.IsValid)
            {
                TempData["BookingError"] = "Vui lòng nhập đầy đủ họ tên và số điện thoại hợp lệ.";
                return RedirectToAction("ProductDetails", "Home", new { id = model.ProductId });
            }

            // Nếu khách đã đăng nhập, gắn đơn này vào tài khoản để hiển thị trong "Tài khoản của tôi"
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (int.TryParse(idClaim, out var userId))
                {
                    model.UserId = userId;
                }
            }

            _bookingService.Add(model);

            TempData["BookingSuccess"] = model.Type switch
            {
                "Purchase" => "Đã ghi nhận yêu cầu đặt cọc mua xe. THINHCAR sẽ liên hệ với bạn sớm nhất!",
                "Rent" => "Đã ghi nhận yêu cầu thuê xe. THINHCAR sẽ liên hệ xác nhận thời hạn thuê sớm nhất!",
                _ => "Đã ghi nhận lịch hẹn lái thử. THINHCAR sẽ gọi điện xác nhận với bạn sớm nhất!"
            };

            return RedirectToAction("ProductDetails", "Home", new { id = model.ProductId });
        }
    }
}
