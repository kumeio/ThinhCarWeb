using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using ThinhCarWeb.Models;
using ThinhCarWeb.Services;

namespace ThinhCarWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ProductService _productService;
        private readonly ContactService _contactService;
        private readonly NewsService _newsService;

        public HomeController(ProductService productService, ContactService contactService, NewsService newsService)
        {
            _productService = productService;
            _contactService = contactService;
            _newsService = newsService;
        }

        public IActionResult Index(string? keyword, string? brand, string? category, string? condition,
            decimal? minPrice, decimal? maxPrice, string? sort)
        {
            var filter = new ProductFilter
            {
                Keyword = keyword,
                Brand = brand,
                Category = category,
                Condition = condition,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                Sort = sort
            };

            var hasFilter = !string.IsNullOrWhiteSpace(keyword) || !string.IsNullOrWhiteSpace(brand) ||
                             !string.IsNullOrWhiteSpace(category) || !string.IsNullOrWhiteSpace(condition) ||
                             minPrice.HasValue || maxPrice.HasValue || !string.IsNullOrWhiteSpace(sort);

            ViewBag.Brands = _productService.GetBrands();
            ViewBag.Filter = filter;
            ViewBag.HasFilter = hasFilter;

            var products = hasFilter ? _productService.Search(filter) : _productService.GetActive();
            return View(products);
        }

        public IActionResult About() => View();

        [HttpGet]
        public IActionResult Contact() => View(new ContactMessage());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(ContactMessage model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Nếu khách đang đăng nhập, gắn UserId để họ xem lại được câu hỏi + câu trả lời
            // trong "Tài khoản của tôi" và nhận thông báo khi Admin trả lời (mục 20).
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(idClaim, out var userId))
            {
                model.UserId = userId;
            }

            _contactService.Add(model);
            TempData["ContactSuccess"] = "Cảm ơn bạn đã liên hệ! THINHCAR sẽ phản hồi sớm nhất.";
            return RedirectToAction(nameof(Contact));
        }

        public IActionResult ProductDetails(int id)
        {
            var product = _productService.GetById(id);
            if (product == null) return NotFound();

            ViewBag.Related = _productService.GetRelated(product);
            return View(product);
        }

        public IActionResult News()
        {
            return View(_newsService.GetActive());
        }

        public IActionResult NewsDetails(int id)
        {
            var news = _newsService.GetById(id);
            if (news == null || !news.IsActive) return NotFound();

            ViewBag.Others = _newsService.GetActive().Where(n => n.Id != id).Take(4).ToList();
            return View(news);
        }

        public IActionResult Compare(string? ids)
        {
            var idList = (ids ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => int.TryParse(s, out var v) ? v : (int?)null)
                .Where(v => v.HasValue)
                .Select(v => v!.Value)
                .Distinct()
                .Take(4)
                .ToList();

            var products = idList.Count > 0 ? _productService.GetByIds(idList) : new List<Product>();
            // giữ đúng thứ tự người dùng chọn
            products = idList.Select(id => products.FirstOrDefault(p => p.Id == id))
                              .Where(p => p != null).Select(p => p!).ToList();

            return View(products);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View();
    }
}
