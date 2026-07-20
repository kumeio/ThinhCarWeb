using Microsoft.EntityFrameworkCore;
using ThinhCarWeb.Data;
using ThinhCarWeb.Models;

namespace ThinhCarWeb.Services
{
    public class BookingService
    {
        private readonly AppDbContext _db;

        public BookingService(AppDbContext db)
        {
            _db = db;
        }

        public List<Booking> GetAll() =>
            _db.Bookings.Include(b => b.Product).OrderByDescending(b => b.CreatedAt).ToList();

        public Booking? GetById(int id) =>
            _db.Bookings.Include(b => b.Product).FirstOrDefault(b => b.Id == id);

        // Dùng cho trang "Tài khoản của tôi": chỉ trả về đơn của đúng khách hàng đang đăng nhập
        public List<Booking> GetByUserId(int userId) =>
            _db.Bookings.Include(b => b.Product)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.CreatedAt)
                .ToList();

        public int PendingCount() => _db.Bookings.Count(b => b.Status == "Pending");

        public void Add(Booking booking)
        {
            booking.CreatedAt = DateTime.Now;
            booking.Status = "Pending";
            _db.Bookings.Add(booking);
            _db.SaveChanges();
        }

        // Trả về Booking sau khi cập nhật (thay vì chỉ bool) để nơi gọi (Admin controller) lấy được
        // UserId + Type + StatusLabel nhằm tạo thông báo đúng nội dung cho đúng khách hàng (mục 18).
        public Booking? UpdateStatus(int id, string status)
        {
            var booking = _db.Bookings.Include(b => b.Product).FirstOrDefault(b => b.Id == id);
            if (booking == null) return null;
            booking.Status = status;
            _db.SaveChanges();
            return booking;
        }

        public bool Delete(int id)
        {
            var booking = _db.Bookings.FirstOrDefault(b => b.Id == id);
            if (booking == null) return false;
            _db.Bookings.Remove(booking);
            _db.SaveChanges();
            return true;
        }
    }
}
