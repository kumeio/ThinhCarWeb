using Microsoft.EntityFrameworkCore;
using ThinhCarWeb.Models;

namespace ThinhCarWeb.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<ProductImage> ProductImages => Set<ProductImage>();
        public DbSet<User> Users => Set<User>();
        public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
        public DbSet<Booking> Bookings => Set<Booking>();
        public DbSet<News> News => Set<News>();
        public DbSet<UsedCarListing> UsedCarListings => Set<UsedCarListing>();
        public DbSet<UsedCarImage> UsedCarImages => Set<UsedCarImage>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<AdminNotification> AdminNotifications => Set<AdminNotification>();
        public DbSet<NegotiationOffer> NegotiationOffers => Set<NegotiationOffer>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>()
                .HasMany(p => p.Images)
                .WithOne(i => i.Product!)
                .HasForeignKey(i => i.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,0)");

            // ---- Lịch sử deal giá (NegotiationOffer) — dùng cho UsedCar ----
            modelBuilder.Entity<NegotiationOffer>()
                .Property(n => n.Price)
                .HasColumnType("decimal(18,0)");

            modelBuilder.Entity<NegotiationOffer>()
                .Property(n => n.PercentAdjustment)
                .HasColumnType("decimal(9,2)");

            modelBuilder.Entity<NegotiationOffer>()
                .HasIndex(n => new { n.EntityType, n.EntityId });

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Product)
                .WithMany()
                .HasForeignKey(b => b.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.User)
                .WithMany()
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // ---- Module Xe cũ đăng bán (UsedCarListing) ----
            modelBuilder.Entity<UsedCarListing>()
                .HasMany(u => u.Images)
                .WithOne(i => i.UsedCarListing!)
                .HasForeignKey(i => i.UsedCarListingId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UsedCarListing>()
                .HasOne(u => u.User)
                .WithMany()
                .HasForeignKey(u => u.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UsedCarListing>()
                .HasOne(u => u.Product)
                .WithMany()
                .HasForeignKey(u => u.ProductId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<UsedCarListing>()
                .Property(u => u.AskingPrice)
                .HasColumnType("decimal(18,0)");

            modelBuilder.Entity<UsedCarListing>()
                .Property(u => u.CurrentOfferPrice)
                .HasColumnType("decimal(18,0)");

            modelBuilder.Entity<UsedCarListing>()
                .Property(u => u.CurrentOfferPercent)
                .HasColumnType("decimal(9,2)");

            // ---- Liên hệ khách hàng (ContactMessage) ----
            // UserId có thể null vì khách chưa đăng nhập vẫn gửi liên hệ được;
            // nếu tài khoản bị xóa thì chỉ gỡ liên kết (SetNull), không xóa luôn tin nhắn.
            modelBuilder.Entity<ContactMessage>()
                .HasOne(m => m.User)
                .WithMany()
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            // ---- Hệ thống thông báo (Notification) ----
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany()
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Notification>()
                .HasIndex(n => new { n.UserId, n.IsRead });

            // ---- Hộp thư thông báo nội bộ cho Admin (AdminNotification) ----
            modelBuilder.Entity<AdminNotification>()
                .HasIndex(n => n.IsRead);
        }
    }
}
