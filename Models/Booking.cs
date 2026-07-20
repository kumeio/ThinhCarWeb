using System.ComponentModel.DataAnnotations;

namespace ThinhCarWeb.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        // Gắn với tài khoản khách hàng đã đăng nhập khi đặt (null nếu là khách vãng lai điền form)
        public int? UserId { get; set; }
        public User? User { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [StringLength(100)]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [StringLength(150)]
        public string? Email { get; set; }

        // "TestDrive" (đặt lịch lái thử) | "Purchase" (đặt cọc mua xe) | "Rent" (thuê xe)
        [Required]
        public string Type { get; set; } = "TestDrive";

        public DateTime? PreferredDate { get; set; }

        // Chỉ dùng khi Type == "Rent": thời hạn thuê xe khách yêu cầu
        public DateTime? RentStartDate { get; set; }
        public DateTime? RentEndDate { get; set; }

        [StringLength(1000)]
        public string? Note { get; set; }

        // "Pending" | "Confirmed" | "Completed" | "Cancelled"
        // Purchase: Chờ duyệt -> Đã cọc -> Đã giao xe
        // Rent: Chờ duyệt -> Đang thuê -> Đã trả xe
        // TestDrive: Chờ xử lý -> Đã xác nhận -> Hoàn tất
        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string TypeLabel => Type switch
        {
            "Purchase" => "Đặt cọc mua xe",
            "Rent" => "Thuê xe",
            _ => "Đặt lịch lái thử"
        };

        public int? RentDurationDays => RentStartDate.HasValue && RentEndDate.HasValue
            ? Math.Max(1, (RentEndDate.Value.Date - RentStartDate.Value.Date).Days)
            : null;

        public string StatusLabel => Type switch
        {
            "Purchase" => Status switch
            {
                "Confirmed" => "Đã cọc",
                "Completed" => "Đã giao xe",
                "Cancelled" => "Đã hủy",
                _ => "Chờ duyệt"
            },
            "Rent" => Status switch
            {
                "Confirmed" => "Đang thuê",
                "Completed" => "Đã trả xe",
                "Cancelled" => "Đã hủy",
                _ => "Chờ duyệt"
            },
            _ => Status switch
            {
                "Confirmed" => "Đã xác nhận",
                "Completed" => "Hoàn tất",
                "Cancelled" => "Đã hủy",
                _ => "Chờ xử lý"
            }
        };
    }
}
