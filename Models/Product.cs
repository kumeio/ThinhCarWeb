using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ThinhCarWeb.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên xe")]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập hãng xe")]
        [StringLength(80)]
        public string Brand { get; set; } = string.Empty;

        // pizza = Xe thể thao, salad = Xe thương mại, noodle = SUV
        [Required]
        public string Category { get; set; } = "pizza";

        [Required(ErrorMessage = "Vui lòng nhập giá")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
        public decimal Price { get; set; }

        [Required]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = "img/dummy-img.png";

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // ---- Thông số kỹ thuật ----

        [Range(1980, 2100, ErrorMessage = "Năm sản xuất không hợp lệ")]
        public int Year { get; set; } = DateTime.Now.Year;

        [Range(0, int.MaxValue)]
        public int Mileage { get; set; } = 0; // số km đã đi (0 nếu xe mới)

        [StringLength(40)]
        public string FuelType { get; set; } = "Xăng"; // Xăng, Dầu, Hybrid, Điện

        [StringLength(40)]
        public string Transmission { get; set; } = "Số tự động"; // Số tự động, Số sàn

        [Range(1, 20)]
        public int SeatCount { get; set; } = 5;

        [StringLength(40)]
        public string Color { get; set; } = string.Empty;

        [StringLength(60)]
        public string Origin { get; set; } = "Nhập khẩu"; // Nhập khẩu, Lắp ráp trong nước

        // "Mới" hoặc "Đã sử dụng"
        [StringLength(20)]
        public string Condition { get; set; } = "Mới";

        // "Available" | "Reserved" | "Sold"
        [StringLength(20)]
        public string Status { get; set; } = "Available";

        public List<ProductImage> Images { get; set; } = new();

        [NotMapped]
        public string CategoryLabel => Category switch
        {
            "pizza" => "Xe thể thao",
            "salad" => "Xe thương mại",
            "noodle" => "SUV",
            "old" => "Xe cũ",
            _ => Category
        };

        [NotMapped]
        public string StatusLabel => Status switch
        {
            "Reserved" => "Đang giữ chỗ",
            "Sold" => "Đã bán",
            _ => "Còn hàng"
        };

        [NotMapped]
        public string PriceFormatted => Price.ToString("N0") + " VNĐ";

        [NotMapped]
        public string MileageFormatted => Condition == "Mới" ? "Xe mới 100%" : Mileage.ToString("N0") + " km";
    }
}
