using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ThinhCarWeb.Models;
using ThinhCarWeb.Services;

namespace ThinhCarWeb.Controllers
{
    // Khách hàng đăng bài bán xe cũ: ảnh xe + tên xe + mô tả. Bắt buộc đăng nhập để sau này
    // khách có thể vào tài khoản xem lại tin đã đăng (chờ duyệt / đã đăng / đã bán).
    [Authorize]
    public class UsedCarController : Controller
    {
        private readonly UsedCarService _usedCarService;
        private readonly IWebHostEnvironment _env;

        public UsedCarController(UsedCarService usedCarService, IWebHostEnvironment env)
        {
            _usedCarService = usedCarService;
            _env = env;
        }

        [HttpGet]
        public IActionResult Create()
        {
            var model = new UsedCarListing
            {
                CustomerName = User.Identity?.Name ?? string.Empty,
                Email = User.FindFirstValue(ClaimTypes.Email)
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UsedCarListing model, List<IFormFile>? imageFiles)
        {
            ModelState.Remove(nameof(UsedCarListing.Status));
            ModelState.Remove(nameof(UsedCarListing.UserId));

            var validImages = imageFiles?.Where(f => f.Length > 0).ToList() ?? new List<IFormFile>();
            if (validImages.Count == 0)
            {
                ModelState.AddModelError(string.Empty, "Vui lòng đăng ít nhất 1 ảnh xe.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(idClaim, out var userId)) return Challenge();
            model.UserId = userId;

            var savedUrls = new List<string>();
            foreach (var file in validImages)
            {
                savedUrls.Add(await SaveImage(file));
            }

            _usedCarService.Add(model, savedUrls);
            TempData["UsedCarSuccess"] = "Đã gửi tin đăng bán xe cũ. THINHCAR sẽ xét duyệt và đăng công khai trong thời gian sớm nhất!";
            return RedirectToAction(nameof(Create));
        }

        private async Task<string> SaveImage(IFormFile file)
        {
            var uploadsDir = Path.Combine(_env.WebRootPath, "img", "uploads");
            Directory.CreateDirectory(uploadsDir);
            var fileName = $"{Guid.NewGuid():N}{Path.GetExtension(file.FileName)}";
            var fullPath = Path.Combine(uploadsDir, fileName);
            using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);
            return $"img/uploads/{fileName}";
        }
    }
}
