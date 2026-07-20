using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ThinhCarWeb.Models
{
    // Thông báo NỘI BỘ cho Admin/showroom — khác với Notification (dành cho khách hàng).
    // Showroom thường chỉ có 1 (hoặc vài) tài khoản Role="Admin" dùng chung, nên thông báo này
    // không gắn với 1 UserId cụ thể mà hiển thị cho BẤT KỲ ai đang đăng nhập Admin (giống 1 hộp thư chung).
    // Mục 5 yêu cầu nâng cấp: "Sau khi khách phản hồi: Admin nhận được thông báo ngay" — bắn ra khi
    // khách gửi yêu cầu mới, hoặc Đồng ý / Từ chối / Trả giá lại trong quá trình deal giá
    // (UsedCarService gọi AdminNotificationService.Add tương ứng).
    public class AdminNotification
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Message { get; set; } = string.Empty;

        // "UsedCar" (Đăng bán xe cũ)
        [StringLength(30)]
        public string Type { get; set; } = "UsedCar";

        // Đường dẫn Admin bấm vào để xử lý ngay, vd: /Admin/UsedCars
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
            "UsedCar" => "bi-car-front-fill",
            _ => "bi-bell"
        };
    }
}
