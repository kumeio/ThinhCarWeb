using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ThinhCarWeb.Models
{
    // Bài đăng bán xe cũ do khách hàng gửi lên.
    // Luồng: khách đăng (ảnh + tên xe + mô tả) -> Admin duyệt/từ chối -> nếu duyệt, hệ thống tự
    // tạo 1 Product công khai ở danh mục "Xe cũ" trên trang chủ.
    public class UsedCarListing
    {
        public int Id { get; set; }

        // Bắt buộc đăng nhập mới đăng bài được, để khách có thể xem lại tin của chính mình sau này.
        public int UserId { get; set; }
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

        [StringLength(300)]
        public string? Address { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên xe")]
        [StringLength(150)]
        public string CarName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập hãng xe")]
        [StringLength(80)]
        public string Brand { get; set; } = string.Empty;

        [StringLength(80)]
        public string? Version { get; set; } // phiên bản

        [Range(1980, 2100, ErrorMessage = "Năm sản xuất không hợp lệ")]
        public int Year { get; set; } = DateTime.Now.Year;

        [StringLength(50)]
        public string? Color { get; set; }

        [StringLength(20)]
        public string? LicensePlate { get; set; }

        [Range(0, int.MaxValue)]
        public int Mileage { get; set; } = 0; // ODO

        [StringLength(30)]
        public string? Transmission { get; set; }

        [StringLength(30)]
        public string? Fuel { get; set; }

        [StringLength(50)]
        public string? Condition { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mô tả xe")]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Range(0, double.MaxValue)]
        public decimal? AskingPrice { get; set; }

        // Quy trình mới (mục 4A trong yêu cầu nâng cấp):
        // "Pending" (Chưa duyệt) -> "Negotiating" (Đang deal giá)
        // -> "Confirmed" (Đã xác nhận giao dịch, xe đã đưa sang Quản lý sản phẩm ở trạng thái Ẩn)
        // hoặc "DealFailed" (Deal thất bại, chờ Admin xóa).
        // "Sold" vẫn được dùng khi Product liên kết được Admin đánh dấu đã bán sau khi Confirmed.
        public string Status { get; set; } = "Pending";

        // Giá / % đang chờ 1 trong 2 bên phản hồi (null nếu hiện không có đề nghị nào đang chờ)
        [Range(0, double.MaxValue)]
        public decimal? CurrentOfferPrice { get; set; }

        public decimal? CurrentOfferPercent { get; set; }

        // "Admin" hoặc "Customer" — ai là người vừa đưa ra đề nghị hiện tại (bên còn lại cần phản hồi)
        [StringLength(20)]
        public string? CurrentOfferBy { get; set; }

        [StringLength(500)]
        public string? RejectReason { get; set; }

        // Khi được duyệt, hệ thống tạo 1 Product tương ứng để hiển thị công khai; lưu lại Id
        // để sau này đồng bộ trạng thái (ví dụ khi xe được bán thì cập nhật lại thành "Sold").
        public int? ProductId { get; set; }
        public Product? Product { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? ReviewedAt { get; set; }

        public List<UsedCarImage> Images { get; set; } = new();

        [NotMapped]
        public string StatusLabel => Status switch
        {
            "Negotiating" => "Đang deal giá",
            "Confirmed" => "Đã xác nhận giao dịch",
            "DealFailed" => "Deal thất bại",
            "Sold" => "Đã bán",
            // Giữ tương thích ngược với dữ liệu cũ trước khi có quy trình deal giá
            "Approved" => "Đã đăng",
            "Rejected" => "Từ chối",
            _ => "Chưa duyệt"
        };

        [NotMapped]
        public string AskingPriceFormatted => AskingPrice.HasValue ? AskingPrice.Value.ToString("N0") + " VNĐ" : "Thỏa thuận";

        [NotMapped]
        public string CurrentOfferPriceFormatted => CurrentOfferPrice.HasValue ? CurrentOfferPrice.Value.ToString("N0") + " VNĐ" : "—";
    }
}
