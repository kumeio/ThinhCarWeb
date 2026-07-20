using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ThinhCarWeb.Models;
using ThinhCarWeb.Services;

namespace ThinhCarWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class NewsController : Controller
    {
        private readonly NewsService _newsService;
        private readonly IWebHostEnvironment _env;

        public NewsController(NewsService newsService, IWebHostEnvironment env)
        {
            _newsService = newsService;
            _env = env;
        }

        public IActionResult Index() => View();

        // Endpoint DataTables gọi bằng AJAX (server-side processing) - Lab 4
        [HttpPost]
        public IActionResult GetList()
        {
            var form = Request.Form;
            int draw = int.TryParse(form["draw"], out var d) ? d : 0;
            int start = int.TryParse(form["start"], out var s) ? s : 0;
            int length = int.TryParse(form["length"], out var l) ? l : 10;
            string? search = form["search[value]"];
            string orderColumnIndex = form["order[0][column]"].ToString();
            string orderDir = string.IsNullOrEmpty(form["order[0][dir]"].ToString()) ? "desc" : form["order[0][dir]"].ToString();
            // Trong bảng: chỉ cột "Tiêu đề" (index 1) cho phép sắp xếp, còn lại mặc định theo ngày đăng
            string sortColumn = orderColumnIndex == "1" ? "title" : "createdAt";

            var (total, filtered, data) = _newsService.GetPaged(search, start, length, sortColumn, orderDir);

            var result = data.Select(n => new
            {
                id = n.Id,
                title = n.Title,
                thumbnail = Url.Content("~/" + n.Thumbnail),
                createdAt = n.CreatedAtFormatted,
                isActive = n.IsActive
            });

            return Json(new { draw, recordsTotal = total, recordsFiltered = filtered, data = result });
        }

        // Lấy dữ liệu 1 tin tức để đổ vào Modal sửa (AJAX) - Lab 5
        [HttpGet]
        public IActionResult GetItem(int id)
        {
            var news = _newsService.GetById(id);
            if (news == null) return NotFound();
            return Json(new
            {
                id = news.Id,
                title = news.Title,
                summary = news.Summary,
                content = news.Content,
                thumbnail = news.Thumbnail,
                isActive = news.IsActive
            });
        }

        // Lưu (thêm mới / cập nhật) qua AJAX, có upload ảnh - Lab 5, Lab 6
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(int id, string title, string summary, string content, bool isActive, IFormFile? thumbnailFile)
        {
            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(summary) || string.IsNullOrWhiteSpace(content))
                return Json(new { success = false, message = "Vui lòng nhập đầy đủ thông tin bắt buộc." });

            string? thumbUrl = null;
            if (thumbnailFile is { Length: > 0 })
                thumbUrl = await SaveImage(thumbnailFile);

            if (id == 0)
            {
                var news = new News
                {
                    Title = title,
                    Summary = summary,
                    Content = content,
                    IsActive = isActive,
                    Thumbnail = thumbUrl ?? "img/dummy-img.png"
                };
                _newsService.Add(news);
            }
            else
            {
                var news = new News
                {
                    Id = id,
                    Title = title,
                    Summary = summary,
                    Content = content,
                    IsActive = isActive
                };
                _newsService.Update(news, thumbUrl);
            }

            return Json(new { success = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var ok = _newsService.Delete(id);
            return Json(new { success = ok });
        }

        // Upload ảnh chèn trong nội dung tin tức (dùng cho trình soạn thảo Quill) - Lab 6
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadContentImage(IFormFile image)
        {
            if (image is not { Length: > 0 })
                return Json(new { success = false, message = "Không có ảnh." });

            var allowed = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var ext = Path.GetExtension(image.FileName).ToLowerInvariant();
            if (!allowed.Contains(ext))
                return Json(new { success = false, message = "Định dạng ảnh không hợp lệ." });

            var url = await SaveImage(image);
            return Json(new { success = true, url = Url.Content("~/" + url) });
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
