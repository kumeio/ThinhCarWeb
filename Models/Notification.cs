using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ThinhCarWeb.Models
{
    // Thông báo gửi tới khách hàng khi có sự kiện liên quan tới họ:
    // - Đơn thuê/mua/lái thử xe đổi trạng thái (mục 18) — Admin/BookingsController gọi khi Admin đổi trạng thái đơn
    // - Tin xe cũ họ đăng đã được bán (mục 19) — UsedCarService.SyncSoldStatus() gọi khi Admin đánh dấu "Đã bán"
    // - Có câu trả lời cho câu hỏi/thắc mắc họ gửi (mục 20) — Admin/MessagesController.Reply() gọi khi Admin trả lời
    public class Notification
    {
        public int Id { get; set; }

        // Thông báo luôn thuộc về đúng 1 khách hàng, không ai khác xem được (đúng tinh thần mục 8).
        public int UserId { get; set; }
        public User? User { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Message { get; set; } = string.Empty;

        // "Booking" (đơn hàng/thuê xe) | "UsedCar" (xe cũ đăng bán) | "Message" (trả lời liên hệ)
        [StringLength(30)]
        public string Type { get; set; } = "Booking";

        // Đường dẫn tương đối để khách bấm vào xem chi tiết, vd: /Dashboard
        [StringLength(300)]
        public string? Link { get; set; }

        public bool IsRead { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [NotMapped]
        public string TimeAgo
        {
            get
            {
                var span = DateTime.Now - CreatedAt;
                if (span.TotalMinutes < 1) return "Vừa xong";
                if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes} phút trước";
                if (span.TotalHours < 24) return $"{(int)span.TotalHours} giờ trước";
                if (span.TotalDays < 30) return $"{(int)span.TotalDays} ngày trước";
                return CreatedAt.ToString("dd/MM/yyyy");
            }
        }

        [NotMapped]
        public string IconClass => Type switch
        {
            "UsedCar" => "fa-car",
            "Message" => "fa-envelope",
            _ => "fa-bell"
        };
    }
}
