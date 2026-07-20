using ThinhCarWeb.Data;
using ThinhCarWeb.Models;

namespace ThinhCarWeb.Services
{
    public class ContactService
    {
        private readonly AppDbContext _db;

        public ContactService(AppDbContext db)
        {
            _db = db;
        }

        public List<ContactMessage> GetAll() =>
            _db.ContactMessages.OrderByDescending(m => m.CreatedAt).ToList();

        public int UnreadCount() => _db.ContactMessages.Count(m => !m.IsRead);

        public void Add(ContactMessage message)
        {
            message.CreatedAt = DateTime.Now;
            _db.ContactMessages.Add(message);
            _db.SaveChanges();
        }

        public void MarkRead(int id)
        {
            var msg = _db.ContactMessages.FirstOrDefault(m => m.Id == id);
            if (msg != null)
            {
                msg.IsRead = true;
                _db.SaveChanges();
            }
        }

        public bool Delete(int id)
        {
            var msg = _db.ContactMessages.FirstOrDefault(m => m.Id == id);
            if (msg == null) return false;
            _db.ContactMessages.Remove(msg);
            _db.SaveChanges();
            return true;
        }

        // Mục 20: lấy các câu hỏi/thắc mắc của đúng khách hàng đang đăng nhập, để hiển thị
        // trong tab "Câu hỏi của tôi" ở trang tài khoản (chỉ áp dụng cho liên hệ gửi lúc đã đăng nhập).
        public List<ContactMessage> GetByUserId(int userId) =>
            _db.ContactMessages.Where(m => m.UserId == userId)
                .OrderByDescending(m => m.CreatedAt)
                .ToList();

        // Admin trả lời 1 câu hỏi/thắc mắc. Trả về bản ghi đã cập nhật (hoặc null nếu không tìm thấy)
        // để controller lấy UserId, dùng bắn thông báo cho đúng khách hàng.
        public ContactMessage? Reply(int id, string replyText)
        {
            var msg = _db.ContactMessages.FirstOrDefault(m => m.Id == id);
            if (msg == null) return null;

            msg.Reply = replyText;
            msg.RepliedAt = DateTime.Now;
            msg.IsRead = true;
            _db.SaveChanges();
            return msg;
        }
    }
}
