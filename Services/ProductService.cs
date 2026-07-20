using Microsoft.EntityFrameworkCore;
using ThinhCarWeb.Data;
using ThinhCarWeb.Models;

namespace ThinhCarWeb.Services
{
    public class ProductFilter
    {
        public string? Keyword { get; set; }
        public string? Brand { get; set; }
        public string? Category { get; set; }
        public string? Condition { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        // "price_asc" | "price_desc" | "newest" | "year_desc"
        public string? Sort { get; set; }
    }

    public class ProductService
    {
        private readonly AppDbContext _db;

        public ProductService(AppDbContext db)
        {
            _db = db;
        }

        public List<Product> GetAll() =>
            _db.Products.Include(p => p.Images).OrderByDescending(p => p.CreatedAt).ToList();

        public List<Product> GetActive() => GetAll().Where(p => p.IsActive).ToList();

        public List<Product> GetByCategory(string category) =>
            GetActive().Where(p => p.Category == category).ToList();

        public List<string> GetBrands() =>
            _db.Products.Select(p => p.Brand).Where(b => !string.IsNullOrWhiteSpace(b))
                .Distinct().OrderBy(b => b).ToList();

        public List<Product> Search(ProductFilter filter)
        {
            var query = _db.Products.Include(p => p.Images).Where(p => p.IsActive).AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Keyword))
            {
                var kw = filter.Keyword.Trim();
                query = query.Where(p => p.Name.Contains(kw) || p.Brand.Contains(kw));
            }
            if (!string.IsNullOrWhiteSpace(filter.Brand))
                query = query.Where(p => p.Brand == filter.Brand);
            if (!string.IsNullOrWhiteSpace(filter.Category))
                query = query.Where(p => p.Category == filter.Category);
            if (!string.IsNullOrWhiteSpace(filter.Condition))
                query = query.Where(p => p.Condition == filter.Condition);
            if (filter.MinPrice.HasValue)
                query = query.Where(p => p.Price >= filter.MinPrice.Value);
            if (filter.MaxPrice.HasValue)
                query = query.Where(p => p.Price <= filter.MaxPrice.Value);

            query = filter.Sort switch
            {
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                "year_desc" => query.OrderByDescending(p => p.Year),
                _ => query.OrderByDescending(p => p.CreatedAt)
            };

            return query.ToList();
        }

        public Product? GetById(int id) =>
            _db.Products.Include(p => p.Images).FirstOrDefault(p => p.Id == id);

        public List<Product> GetByIds(IEnumerable<int> ids) =>
            _db.Products.Include(p => p.Images).Where(p => ids.Contains(p.Id)).ToList();

        public List<Product> GetRelated(Product product, int take = 4) =>
            _db.Products.Include(p => p.Images)
                .Where(p => p.Id != product.Id && p.IsActive && p.Category == product.Category)
                .OrderByDescending(p => p.CreatedAt)
                .Take(take)
                .ToList();

        public void Add(Product product)
        {
            product.CreatedAt = DateTime.Now;
            _db.Products.Add(product);
            _db.SaveChanges();
        }

        public bool Update(Product product, List<string>? newImageUrls = null)
        {
            var existing = _db.Products.Include(p => p.Images).FirstOrDefault(p => p.Id == product.Id);
            if (existing == null) return false;

            existing.Name = product.Name;
            existing.Brand = product.Brand;
            existing.Category = product.Category;
            existing.Price = product.Price;
            existing.Description = product.Description;
            existing.IsActive = product.IsActive;
            existing.Year = product.Year;
            existing.Mileage = product.Mileage;
            existing.FuelType = product.FuelType;
            existing.Transmission = product.Transmission;
            existing.SeatCount = product.SeatCount;
            existing.Color = product.Color;
            existing.Origin = product.Origin;
            existing.Condition = product.Condition;
            existing.Status = product.Status;
            if (!string.IsNullOrWhiteSpace(product.ImageUrl))
                existing.ImageUrl = product.ImageUrl;

            if (newImageUrls is { Count: > 0 })
            {
                var startOrder = existing.Images.Count == 0 ? 0 : existing.Images.Max(i => i.SortOrder) + 1;
                foreach (var url in newImageUrls)
                {
                    existing.Images.Add(new ProductImage { ImageUrl = url, SortOrder = startOrder++ });
                }
                // ảnh đại diện luôn đồng bộ với ảnh đầu tiên nếu chưa có ảnh nào trước đó
                if (string.IsNullOrWhiteSpace(product.ImageUrl) && existing.Images.Count == newImageUrls.Count)
                    existing.ImageUrl = existing.Images.First().ImageUrl;
            }

            _db.SaveChanges();
            return true;
        }

        public bool RemoveImage(int productId, int imageId)
        {
            var img = _db.ProductImages.FirstOrDefault(i => i.Id == imageId && i.ProductId == productId);
            if (img == null) return false;
            _db.ProductImages.Remove(img);
            _db.SaveChanges();
            return true;
        }

        public bool UpdateStatus(int id, string status)
        {
            var existing = _db.Products.FirstOrDefault(p => p.Id == id);
            if (existing == null) return false;
            existing.Status = status;
            _db.SaveChanges();
            return true;
        }

        public bool ToggleActive(int id)
        {
            var existing = _db.Products.FirstOrDefault(p => p.Id == id);
            if (existing == null) return false;
            existing.IsActive = !existing.IsActive;
            _db.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            var existing = _db.Products.FirstOrDefault(p => p.Id == id);
            if (existing == null) return false;
            _db.Products.Remove(existing);
            _db.SaveChanges();
            return true;
        }
    }
}
