using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ThinhCarWeb.Models
{
    // Lịch sử "deal giá" qua lại giữa Admin và khách hàng cho luồng:
    // - UsedCarListing (Đăng bán xe cũ: khách nhờ salon bán hộ)
    // Mỗi lần Admin đề xuất giá hoặc khách đồng ý / từ chối / trả giá lại đều được ghi lại 1 dòng ở đây,
    // để cả Admin và khách xem lại được toàn bộ quá trình thương lượng.
    public class NegotiationOffer
    {
        public int Id { get; set; }

        // "UsedCar"
        [Required]
        [StringLength(20)]
        public string EntityType { get; set; } = string.Empty;

        public int EntityId { get; set; }

        // "Admin" | "Customer"
        [Required]
        [StringLength(20)]
        public string OfferedBy { get; set; } = string.Empty;

        // "Offer" (đề xuất giá mới) | "Accept" (đồng ý) | "Reject" (từ chối/kết thúc)
        [Required]
        [StringLength(20)]
        public string Action { get; set; } = "Offer";

        [Range(0, double.MaxValue)]
        public decimal? Price { get; set; }

        // % điều chỉnh so với giá gốc, nếu Admin chọn cách tăng theo % thay vì nhập thẳng giá
        public decimal? PercentAdjustment { get; set; }

        [StringLength(500)]
        public string? Note { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [NotMapped]
        public string ActionLabel => (OfferedBy, Action) switch
        {
            ("Admin", "Offer") => "Showroom đề xuất giá",
            ("Customer", "Offer") => "Khách trả giá lại",
            ("Admin", "Accept") => "Showroom đồng ý",
            ("Customer", "Accept") => "Khách đồng ý",
            ("Admin", "Reject") => "Showroom từ chối / kết thúc",
            ("Customer", "Reject") => "Khách từ chối",
            _ => Action
        };

        [NotMapped]
        public string PriceFormatted => Price.HasValue ? Price.Value.ToString("N0") + " VNĐ" : "—";
    }
}
