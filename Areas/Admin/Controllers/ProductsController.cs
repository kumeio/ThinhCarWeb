using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ThinhCarWeb.Models;
using ThinhCarWeb.Services;

namespace ThinhCarWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductsController : Controller
    {
        private readonly ProductService _productService;
        private readonly UsedCarService _usedCarService;
        private readonly IWebHostEnvironment _env;

        public ProductsController(ProductService productService, UsedCarService usedCarService, IWebHostEnvironment env)
        {
            _productService = productService;
            _usedCarService = usedCarService;
            _env = env;
        }

        public IActionResult Index()
        {
            return View(_productService.GetAll());
        }

        [HttpGet]
        public IActionResult Create() => View(new Product());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product model, List<IFormFile>? imageFiles)
        {
            if (!ModelState.IsValid) return View(model);

            var savedUrls = new List<string>();
            if (imageFiles is { Count: > 0 })
            {
                foreach (var file in imageFiles.Where(f => f.Length > 0))
                {
                    savedUrls.Add(await SaveImage(file));
                }
            }

            if (savedUrls.Count > 0)
            {
                model.ImageUrl = savedUrls[0];
                model.Images = savedUrls.Select((url, i) => new ProductImage { ImageUrl = url, SortOrder = i }).ToList();
            }

            _productService.Add(model);
            TempData["Success"] = "Đã thêm sản phẩm mới.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = _productService.GetById(id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product model, List<IFormFile>? imageFiles)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            var newUrls = new List<string>();
            if (imageFiles is { Count: > 0 })
            {
                foreach (var file in imageFiles.Where(f => f.Length > 0))
                {
                    newUrls.Add(await SaveImage(file));
                }
                if (newUrls.Count > 0)
                    model.ImageUrl = newUrls[0];
            }

            var ok = _productService.Update(model, newUrls);
            if (!ok) return NotFound();

            TempData["Success"] = "Đã cập nhật sản phẩm.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveImage(int productId, int imageId)
        {
            _productService.RemoveImage(productId, imageId);
            return RedirectToAction(nameof(Edit), new { id = productId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(int id, string status)
        {
            _productService.UpdateStatus(id, status);
            // Nếu xe này vốn là 1 tin đăng bán xe cũ đã duyệt, đồng bộ lại trạng thái "Đã bán"
            // để khách hàng nhìn thấy đúng tình trạng tin của mình.
            if (status == "Sold")
            {
                _usedCarService.SyncSoldStatus(id);
            }
            TempData["Success"] = "Đã cập nhật tình trạng kho xe.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleActive(int id)
        {
            _productService.ToggleActive(id);
            TempData["Success"] = "Đã cập nhật trạng thái hiển thị.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            _productService.Delete(id);
            TempData["Success"] = "Đã xóa sản phẩm.";
            return RedirectToAction(nameof(Index));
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
