using System.Security.Cryptography;
using ThinhCarWeb.Models;

namespace ThinhCarWeb.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext db)
        {
            db.Database.EnsureCreated();
            SchemaPatcher.PatchSchema(db);

            if (!db.Users.Any())
            {
                var admin = new User
                {
                    FullName = "Quản trị viên",
                    Email = "admin@thinhcar.vn",
                    Role = "Admin",
                    CreatedAt = DateTime.Now
                };
                SetPassword(admin, "Admin@123");
                db.Users.Add(admin);
                db.SaveChanges();
            }

            if (!db.Products.Any())
            {
                var products = new List<Product>
                {
                    new()
                    {
                        Name = "Mazda MX-5", Brand = "Mazda", Category = "pizza", Price = 1200000000,
                        Description = "Mẫu roadster mui trần nổi tiếng với thiết kế thể thao nhỏ gọn, vô lăng chính xác và cảm giác lái phấn khích.",
                        ImageUrl = "img/gallery/xe the thao-1.5.jpg", Year = 2024, Mileage = 0,
                        FuelType = "Xăng", Transmission = "Số sàn", SeatCount = 2, Color = "Đỏ",
                        Origin = "Nhập khẩu", Condition = "Mới", Status = "Available",
                        Images = new List<ProductImage>
                        {
                            new() { ImageUrl = "img/gallery/xe the thao-1.5.jpg", SortOrder = 0 },
                            new() { ImageUrl = "img/img-01.jpg", SortOrder = 1 },
                        }
                    },
                    new()
                    {
                        Name = "Ford Transit", Brand = "Ford", Category = "salad", Price = 1250000000,
                        Description = "Dòng xe van thương mại với khoang chở hàng rộng rãi, động cơ bền bỉ tiết kiệm nhiên liệu.",
                        ImageUrl = "img/gallery/xe thuong mai-01.jpg", Year = 2023, Mileage = 0,
                        FuelType = "Dầu", Transmission = "Số tự động", SeatCount = 16, Color = "Trắng",
                        Origin = "Lắp ráp trong nước", Condition = "Mới", Status = "Available",
                        Images = new List<ProductImage>
                        {
                            new() { ImageUrl = "img/gallery/xe thuong mai-01.jpg", SortOrder = 0 },
                        }
                    },
                    new()
                    {
                        Name = "Toyota Fortuner", Brand = "Toyota", Category = "noodle", Price = 1350000000,
                        Description = "Mẫu SUV 7 chỗ với độ bền cao, khung gầm chắc chắn, khả năng vận hành ổn định trên nhiều địa hình.",
                        ImageUrl = "img/gallery/suv-01.jpg", Year = 2024, Mileage = 0,
                        FuelType = "Dầu", Transmission = "Số tự động", SeatCount = 7, Color = "Đen",
                        Origin = "Nhập khẩu", Condition = "Mới", Status = "Available",
                        Images = new List<ProductImage>
                        {
                            new() { ImageUrl = "img/gallery/suv-01.jpg", SortOrder = 0 },
                        }
                    },
                    new()
                    {
                        Name = "Toyota Camry", Brand = "Toyota", Category = "pizza", Price = 1050000000,
                        Description = "Sedan hạng D sang trọng, vận hành êm ái, nhiều trang bị an toàn hiện đại.",
                        ImageUrl = "img/camry.jpg", Year = 2022, Mileage = 18000,
                        FuelType = "Xăng", Transmission = "Số tự động", SeatCount = 5, Color = "Bạc",
                        Origin = "Lắp ráp trong nước", Condition = "Đã sử dụng", Status = "Available",
                        Images = new List<ProductImage>
                        {
                            new() { ImageUrl = "img/camry.jpg", SortOrder = 0 },
                        }
                    },
                };
                db.Products.AddRange(products);
                db.SaveChanges();
            }
        }

        private static void SetPassword(User user, string password)
        {
            var saltBytes = RandomNumberGenerator.GetBytes(16);
            user.PasswordSalt = Convert.ToBase64String(saltBytes);
            using var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, 100_000, HashAlgorithmName.SHA256);
            user.PasswordHash = Convert.ToBase64String(pbkdf2.GetBytes(32));
        }
    }
}
