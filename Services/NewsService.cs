using ThinhCarWeb.Data;
using ThinhCarWeb.Models;

namespace ThinhCarWeb.Services
{
    public class NewsService
    {
        private readonly AppDbContext _db;

        public NewsService(AppDbContext db)
        {
            _db = db;
        }

        public List<News> GetActive() =>
            _db.News.Where(n => n.IsActive).OrderByDescending(n => n.CreatedAt).ToList();

        public News? GetById(int id) => _db.News.FirstOrDefault(n => n.Id == id);

        // Dùng cho DataTables server-side processing (Lab 4)
        public (int total, int filtered, List<News> data) GetPaged(string? search, int start, int length, string sortColumn, string sortDir)
        {
            var query = _db.News.AsQueryable();
            var total = query.Count();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var kw = search.Trim();
                query = query.Where(n => n.Title.Contains(kw) || n.Summary.Contains(kw));
            }

            var filtered = query.Count();

            query = (sortColumn, sortDir) switch
            {
                ("title", "asc") => query.OrderBy(n => n.Title),
                ("title", "desc") => query.OrderByDescending(n => n.Title),
                _ => query.OrderByDescending(n => n.CreatedAt)
            };

            if (length > 0)
                query = query.Skip(start).Take(length);

            return (total, filtered, query.ToList());
        }

        public void Add(News news)
        {
            news.CreatedAt = DateTime.Now;
            _db.News.Add(news);
            _db.SaveChanges();
        }

        public bool Update(News news, string? newThumbnail)
        {
            var existing = _db.News.FirstOrDefault(n => n.Id == news.Id);
            if (existing == null) return false;

            existing.Title = news.Title;
            existing.Summary = news.Summary;
            existing.Content = news.Content;
            existing.IsActive = news.IsActive;
            if (!string.IsNullOrWhiteSpace(newThumbnail))
                existing.Thumbnail = newThumbnail;

            _db.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            var existing = _db.News.FirstOrDefault(n => n.Id == id);
            if (existing == null) return false;
            _db.News.Remove(existing);
            _db.SaveChanges();
            return true;
        }
    }
}
