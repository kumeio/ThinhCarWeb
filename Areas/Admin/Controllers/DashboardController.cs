using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ThinhCarWeb.Services;

namespace ThinhCarWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ProductService _productService;
        private readonly ContactService _contactService;
        private readonly UserService _userService;
        private readonly BookingService _bookingService;
        private readonly UsedCarService _usedCarService;

        public DashboardController(ProductService productService, ContactService contactService,
            UserService userService, BookingService bookingService,
            UsedCarService usedCarService)
        {
            _productService = productService;
            _contactService = contactService;
            _userService = userService;
            _bookingService = bookingService;
            _usedCarService = usedCarService;
        }

        public IActionResult Index()
        {
            ViewBag.ProductCount = _productService.GetAll().Count;
            ViewBag.MessageCount = _contactService.GetAll().Count;
            ViewBag.UnreadCount = _contactService.UnreadCount();
            ViewBag.UserCount = _userService.GetCustomers().Count;
            ViewBag.BookingCount = _bookingService.GetAll().Count;
            ViewBag.PendingBookingCount = _bookingService.PendingCount();
            ViewBag.UsedCarCount = _usedCarService.GetAll().Count;
            ViewBag.PendingUsedCarCount = _usedCarService.PendingCount();
            return View();
        }

        // Dữ liệu biểu đồ thống kê theo tháng trong năm được chọn (Lab 14 - Chart.js)
        [HttpGet]
        public IActionResult GetChartData(int? year)
        {
            var y = year ?? DateTime.Now.Year;

            var bookings = _bookingService.GetAll().Where(b => b.CreatedAt.Year == y).ToList();
            var soldProducts = _productService.GetAll()
                .Where(p => p.Status == "Sold" && p.CreatedAt.Year == y).ToList();

            var bookingByMonth = new int[12];
            var soldByMonth = new int[12];

            foreach (var b in bookings) bookingByMonth[b.CreatedAt.Month - 1]++;
            foreach (var p in soldProducts) soldByMonth[p.CreatedAt.Month - 1]++;

            return Json(new
            {
                year = y,
                labels = Enumerable.Range(1, 12).Select(m => $"Tháng {m}").ToArray(),
                bookings = bookingByMonth,
                sold = soldByMonth
            });
        }
    }
}
