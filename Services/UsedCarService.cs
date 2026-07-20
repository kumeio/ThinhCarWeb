using Microsoft.EntityFrameworkCore;
using ThinhCarWeb.Data;
using ThinhCarWeb.Models;

namespace ThinhCarWeb.Services
{
    public class UsedCarService
    {
        private readonly AppDbContext _db;
        private readonly NotificationService _notificationService;
        private readonly AdminNotificationService _adminNotificationService;

        public UsedCarService(AppDbContext db, NotificationService notificationService, AdminNotificationService adminNotificationService)
        {
            _db = db;
            _notificationService = notificationService;
            _adminNotificationService = adminNotificationService;
        }

        public List<UsedCarListing> GetAll() =>
            _db.UsedCarListings.Include(u => u.Images).Include(u => u.User)
                .OrderByDescending(u => u.CreatedAt).ToList();

        public List<UsedCarListing> GetByUserId(int userId) =>
            _db.UsedCarListings.Include(u => u.Images)
                .Where(u => u.UserId == userId)
                .OrderByDescending(u => u.CreatedAt).ToList();

        public UsedCarListing? GetById(int id) =>
            _db.UsedCarListings.Include(u => u.Images).Include(u => u.User)
                .FirstOrDefault(u => u.Id == id);

        // Số tin cần Admin để mắt tới: chờ duyệt lần đầu, hoặc khách vừa trả giá lại cần Admin phản hồi.
        public int PendingCount() =>
            _db.UsedCarListings.Count(u => u.Status == "Pending"
                || (u.Status == "Negotiating" && u.CurrentOfferBy == "Customer"));

        public List<NegotiationOffer> GetNegotiations(int listingId) =>
            _db.NegotiationOffers.Where(n => n.EntityType == "UsedCar" && n.EntityId == listingId)
                .OrderBy(n => n.CreatedAt).ToList();

        public void Add(UsedCarListing listing, List<string> imageUrls)
        {
            listing.CreatedAt = DateTime.Now;
            listing.Status = "Pending";
            listing.ReviewedAt = null;
            listing.RejectReason = null;
            listing.ProductId = null;
            listing.CurrentOfferPrice = null;
            listing.CurrentOfferPercent = null;
            listing.CurrentOfferBy = null;
            listing.Images = imageUrls
                .Select((url, i) => new UsedCarImage { ImageUrl = url, SortOrder = i })
                .ToList();

            _db.UsedCarListings.Add(listing);
            _db.SaveChanges();

            _adminNotificationService.Add(
                title: "Tin đăng bán xe cũ mới",
                message: $"{listing.CustomerName} vừa đăng bán xe \"{listing.CarName}\", giá mong muốn {listing.AskingPriceFormatted}.",
                type: "UsedCar",
                link: "/Admin/UsedCars");
        }

        // Admin đề xuất giá mua lại — nhập thẳng giá hoặc tăng theo % so với giá khách mong muốn (AskingPrice).
        // Chuyển trạng thái sang "Đang deal giá" và gửi thông báo cho khách để họ Đồng ý / Từ chối / Trả giá lại.
        public bool AdminOffer(int id, decimal? price, decimal? percent, string? note)
        {
            var listing = _db.UsedCarListings.FirstOrDefault(u => u.Id == id);
            if (listing == null) return false;

            var finalPrice = ResolveOfferPrice(listing.AskingPrice, price, percent);
            if (finalPrice == null) return false;

            listing.Status = "Negotiating";
            listing.CurrentOfferPrice = finalPrice;
            listing.CurrentOfferPercent = percent;
            listing.CurrentOfferBy = "Admin";
            _db.SaveChanges();

            LogOffer("UsedCar", id, "Admin", "Offer", finalPrice, percent, note);

            _notificationService.Add(
                userId: listing.UserId,
                title: "THINHCAR đề xuất giá mua xe của bạn",
                message: $"Showroom đề xuất mua xe \"{listing.CarName}\" với giá {finalPrice.Value:N0} VNĐ. " +
                          "Vào Tài khoản của tôi để đồng ý, từ chối hoặc trả giá lại.",
                type: "UsedCar",
                link: "/Dashboard#usedcars");

            return true;
        }

        // Khách phản hồi đề nghị hiện tại của Admin: "Accept" | "Reject" | "Counter" (trả giá lại).
        public bool CustomerRespond(int id, int userId, string action, decimal? counterPrice, string? note)
        {
            var listing = _db.UsedCarListings.Include(u => u.Images)
                .FirstOrDefault(u => u.Id == id && u.UserId == userId);
            if (listing == null) return false;
            if (listing.Status != "Negotiating" || listing.CurrentOfferBy != "Admin") return false;

            switch (action)
            {
                case "Accept":
                    LogOffer("UsedCar", id, "Customer", "Accept", listing.CurrentOfferPrice, null, note);
                    ConfirmDeal(listing);
                    _adminNotificationService.Add(
                        title: "Khách đồng ý giao dịch bán xe",
                        message: $"{listing.CustomerName} đã đồng ý bán xe \"{listing.CarName}\" với giá đã đề xuất. Sản phẩm đã được tạo (trạng thái Ẩn).",
                        type: "UsedCar",
                        link: "/Admin/UsedCars");
                    break;

                case "Reject":
                    listing.Status = "DealFailed";
                    listing.CurrentOfferBy = null;
                    _db.SaveChanges();
                    LogOffer("UsedCar", id, "Customer", "Reject", listing.CurrentOfferPrice, null, note);
                    _adminNotificationService.Add(
                        title: "Khách từ chối giá đề xuất",
                        message: $"{listing.CustomerName} đã từ chối đề xuất mua xe \"{listing.CarName}\". Deal thất bại.",
                        type: "UsedCar",
                        link: "/Admin/UsedCars");
                    break;

                case "Counter":
                    if (!counterPrice.HasValue || counterPrice.Value <= 0) return false;
                    listing.CurrentOfferPrice = counterPrice;
                    listing.CurrentOfferPercent = null;
                    listing.CurrentOfferBy = "Customer";
                    _db.SaveChanges();
                    LogOffer("UsedCar", id, "Customer", "Offer", counterPrice, null, note);
                    _adminNotificationService.Add(
                        title: "Khách trả giá lại",
                        message: $"{listing.CustomerName} đề xuất giá {counterPrice.Value:N0} VNĐ cho xe \"{listing.CarName}\". Cần Admin phản hồi.",
                        type: "UsedCar",
                        link: "/Admin/UsedCars");
                    break;

                default:
                    return false;
            }

            return true;
        }

        // Admin đồng ý mức giá khách vừa trả lại (chốt giao dịch ngay theo giá đó).
        public bool AdminAcceptCustomerOffer(int id, string? note)
        {
            var listing = _db.UsedCarListings.Include(u => u.Images).FirstOrDefault(u => u.Id == id);
            if (listing == null || listing.Status != "Negotiating" || listing.CurrentOfferBy != "Customer") return false;

            LogOffer("UsedCar", id, "Admin", "Accept", listing.CurrentOfferPrice, null, note);
            ConfirmDeal(listing);
            return true;
        }

        // Admin từ chối / kết thúc deal (áp dụng cho cả lúc mới gửi lẫn giữa lúc đang deal).
        public bool AdminReject(int id, string? reason)
        {
            var listing = _db.UsedCarListings.FirstOrDefault(u => u.Id == id);
            if (listing == null) return false;

            listing.Status = "DealFailed";
            listing.RejectReason = string.IsNullOrWhiteSpace(reason) ? null : reason;
            listing.ReviewedAt = DateTime.Now;
            listing.CurrentOfferBy = null;
            _db.SaveChanges();

            LogOffer("UsedCar", id, "Admin", "Reject", null, null, reason);

            _notificationService.Add(
                userId: listing.UserId,
                title: "Yêu cầu đăng bán xe không thành công",
                message: $"Rất tiếc, giao dịch cho xe \"{listing.CarName}\" không thể tiếp tục." +
                          (string.IsNullOrWhiteSpace(reason) ? "" : $" Lý do: {reason}"),
                type: "UsedCar",
                link: "/Dashboard#usedcars");

            return true;
        }

        // Hai bên đã thống nhất giá: chuyển "Đã xác nhận giao dịch" và tự tạo Product ở danh mục
        // "Xe cũ", trạng thái Ẩn (IsActive = false) để Admin chỉnh sửa/SEO trước khi công khai (mục 6).
        private void ConfirmDeal(UsedCarListing listing)
        {
            var orderedImages = listing.Images.OrderBy(i => i.SortOrder).ToList();

            var product = new Product
            {
                Name = listing.CarName,
                Brand = listing.Brand,
                Category = "old",
                Price = listing.CurrentOfferPrice ?? listing.AskingPrice ?? 0,
                Description = listing.Description,
                ImageUrl = orderedImages.Select(i => i.ImageUrl).FirstOrDefault() ?? "img/dummy-img.png",
                IsActive = false, // Ẩn — Admin cần chỉnh sửa/SEO trước khi Publish công khai
                CreatedAt = DateTime.Now,
                Year = listing.Year,
                Mileage = listing.Mileage,
                Transmission = string.IsNullOrWhiteSpace(listing.Transmission) ? "Số tự động" : listing.Transmission,
                FuelType = string.IsNullOrWhiteSpace(listing.Fuel) ? "Xăng" : listing.Fuel,
                Color = listing.Color ?? string.Empty,
                Condition = "Đã sử dụng",
                Status = "Available",
                Images = orderedImages
                    .Select(i => new ProductImage { ImageUrl = i.ImageUrl, SortOrder = i.SortOrder })
                    .ToList()
            };

            _db.Products.Add(product);
            listing.Status = "Confirmed";
            listing.CurrentOfferBy = null;
            listing.ReviewedAt = DateTime.Now;
            _db.SaveChanges(); // lưu để Product được cấp Id

            listing.ProductId = product.Id;
            _db.SaveChanges();

            _notificationService.Add(
                userId: listing.UserId,
                title: "Giao dịch đã được xác nhận",
                message: $"Hai bên đã thống nhất giá {product.Price:N0} VNĐ cho xe \"{listing.CarName}\". " +
                          "THINHCAR sẽ hoàn tất thủ tục và liên hệ với bạn sớm nhất.",
                type: "UsedCar",
                link: "/Dashboard#usedcars");
        }

        private static decimal? ResolveOfferPrice(decimal? basePrice, decimal? price, decimal? percent)
        {
            if (price.HasValue && price.Value > 0) return price;
            if (percent.HasValue && basePrice.HasValue)
                return Math.Round(basePrice.Value * (1 + percent.Value / 100m), 0);
            return null;
        }

        private void LogOffer(string entityType, int entityId, string offeredBy, string action,
            decimal? price, decimal? percent, string? note)
        {
            _db.NegotiationOffers.Add(new NegotiationOffer
            {
                EntityType = entityType,
                EntityId = entityId,
                OfferedBy = offeredBy,
                Action = action,
                Price = price,
                PercentAdjustment = percent,
                Note = string.IsNullOrWhiteSpace(note) ? null : note,
                CreatedAt = DateTime.Now
            });
            _db.SaveChanges();
        }

        // Gọi khi Product liên kết (được tạo từ 1 bài đăng xe cũ) đổi trạng thái sang "Sold",
        // để đồng bộ lại tin đăng gốc của khách hàng.
        // Đồng thời bắn thông báo cho đúng khách hàng đã đăng bài xe cũ đó.
        public void SyncSoldStatus(int productId)
        {
            var listing = _db.UsedCarListings.FirstOrDefault(u => u.ProductId == productId);
            if (listing != null && listing.Status == "Confirmed")
            {
                listing.Status = "Sold";
                _db.SaveChanges();

                _notificationService.Add(
                    userId: listing.UserId,
                    title: "Xe cũ của bạn đã được bán",
                    message: $"Tin đăng \"{listing.CarName}\" bạn gửi đã được đánh dấu là đã bán.",
                    type: "UsedCar",
                    link: "/Dashboard#usedcars");
            }
        }

        public bool Delete(int id)
        {
            var listing = _db.UsedCarListings.FirstOrDefault(u => u.Id == id);
            if (listing == null) return false;
            _db.UsedCarListings.Remove(listing);
            _db.SaveChanges();
            return true;
        }
    }
}
