using Microsoft.EntityFrameworkCore;

namespace ThinhCarWeb.Data
{
    // EF Core Database.EnsureCreated() chỉ tự tạo bảng khi database CÒN TRỐNG HOÀN TOÀN.
    // Database thật (somee.com) đã được tạo từ trước khi các bảng/cột dưới đây được thêm vào
    // model (News, các cột mở rộng của UsedCarListings...), nên EnsureCreated() sẽ KHÔNG tự
    // thêm chúng vào database đã tồn tại.
    //
    // Tính năng "Thu mua xe cũ" (TradeIn) đã bị gỡ khỏi code (xem HANDOFF-TradeIn-Removal.md).
    // Đoạn dưới đây có patch DROP các bảng TradeInRequests/TradeInImages còn sót lại trên các
    // database đã tạo từ trước, để dọn sạch luôn cả CSDL, không chỉ code.
    //
    // PatchSchema() chạy mỗi lần ứng dụng khởi động, dùng SQL có kiểm tra IF NOT EXISTS nên
    // an toàn để chạy lặp lại nhiều lần (không tạo trùng, không mất dữ liệu cũ). Nhờ vậy chỉ
    // cần deploy code mới và khởi động lại ứng dụng là database tự động được bổ sung đầy đủ,
    // không cần thao tác SQL thủ công qua SSMS / somee.com control panel nữa.
    public static class SchemaPatcher
    {
        public static void PatchSchema(AppDbContext db)
        {
            try
            {
                db.Database.ExecuteSqlRaw(@"
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'News')
BEGIN
    CREATE TABLE [News] (
        [Id] int NOT NULL IDENTITY(1,1),
        [Title] nvarchar(200) NOT NULL DEFAULT N'',
        [Thumbnail] nvarchar(300) NOT NULL DEFAULT N'img/dummy-img.png',
        [Summary] nvarchar(500) NOT NULL DEFAULT N'',
        [Content] nvarchar(max) NOT NULL DEFAULT N'',
        [IsActive] bit NOT NULL DEFAULT 1,
        [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
        CONSTRAINT [PK_News] PRIMARY KEY ([Id])
    );
END
");

                db.Database.ExecuteSqlRaw(@"
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'UsedCarListings')
BEGIN
    CREATE TABLE [UsedCarListings] (
        [Id] int NOT NULL IDENTITY(1,1),
        [UserId] int NOT NULL,
        [CarName] nvarchar(150) NOT NULL DEFAULT N'',
        [Brand] nvarchar(80) NOT NULL DEFAULT N'',
        [Year] int NOT NULL DEFAULT 0,
        [Mileage] int NOT NULL DEFAULT 0,
        [Description] nvarchar(2000) NOT NULL DEFAULT N'',
        [AskingPrice] decimal(18,0) NULL,
        [Status] nvarchar(max) NOT NULL DEFAULT N'Pending',
        [RejectReason] nvarchar(500) NULL,
        [ProductId] int NULL,
        [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
        [ReviewedAt] datetime2 NULL,
        CONSTRAINT [PK_UsedCarListings] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UsedCarListings_Users_UserId] FOREIGN KEY ([UserId])
            REFERENCES [Users] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_UsedCarListings_Products_ProductId] FOREIGN KEY ([ProductId])
            REFERENCES [Products] ([Id]) ON DELETE SET NULL
    );
    CREATE INDEX [IX_UsedCarListings_UserId] ON [UsedCarListings] ([UserId]);
    CREATE INDEX [IX_UsedCarListings_ProductId] ON [UsedCarListings] ([ProductId]);
END
");

                db.Database.ExecuteSqlRaw(@"
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'UsedCarImages')
BEGIN
    CREATE TABLE [UsedCarImages] (
        [Id] int NOT NULL IDENTITY(1,1),
        [UsedCarListingId] int NOT NULL,
        [ImageUrl] nvarchar(max) NOT NULL,
        [SortOrder] int NOT NULL DEFAULT 0,
        CONSTRAINT [PK_UsedCarImages] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UsedCarImages_UsedCarListings_UsedCarListingId] FOREIGN KEY ([UsedCarListingId])
            REFERENCES [UsedCarListings] ([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_UsedCarImages_UsedCarListingId] ON [UsedCarImages] ([UsedCarListingId]);
END
");

                db.Database.ExecuteSqlRaw(@"
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Notifications')
BEGIN
    CREATE TABLE [Notifications] (
        [Id] int NOT NULL IDENTITY(1,1),
        [UserId] int NOT NULL,
        [Title] nvarchar(150) NOT NULL DEFAULT N'',
        [Message] nvarchar(500) NOT NULL DEFAULT N'',
        [Type] nvarchar(30) NOT NULL DEFAULT N'Info',
        [Link] nvarchar(300) NULL,
        [IsRead] bit NOT NULL DEFAULT 0,
        [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
        CONSTRAINT [PK_Notifications] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Notifications_Users_UserId] FOREIGN KEY ([UserId])
            REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_Notifications_UserId_IsRead] ON [Notifications] ([UserId], [IsRead]);
END
");

                // ---- Mục 4: quy trình xử lý deal giá (Chưa duyệt -> Đang deal giá -> Xác nhận/Thất bại) ----
                db.Database.ExecuteSqlRaw(@"
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'NegotiationOffers')
BEGIN
    CREATE TABLE [NegotiationOffers] (
        [Id] int NOT NULL IDENTITY(1,1),
        [EntityType] nvarchar(20) NOT NULL,
        [EntityId] int NOT NULL,
        [OfferedBy] nvarchar(20) NOT NULL,
        [Action] nvarchar(20) NOT NULL DEFAULT N'Offer',
        [Price] decimal(18,0) NULL,
        [PercentAdjustment] decimal(9,2) NULL,
        [Note] nvarchar(500) NULL,
        [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
        CONSTRAINT [PK_NegotiationOffers] PRIMARY KEY ([Id])
    );
    CREATE INDEX [IX_NegotiationOffers_EntityType_EntityId] ON [NegotiationOffers] ([EntityType], [EntityId]);
END
");

                // ---- Mục 5: hộp thư thông báo nội bộ cho Admin (khách vừa gửi yêu cầu / phản hồi deal) ----
                db.Database.ExecuteSqlRaw(@"
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AdminNotifications')
BEGIN
    CREATE TABLE [AdminNotifications] (
        [Id] int NOT NULL IDENTITY(1,1),
        [Title] nvarchar(150) NOT NULL DEFAULT N'',
        [Message] nvarchar(500) NOT NULL DEFAULT N'',
        [Type] nvarchar(30) NOT NULL DEFAULT N'UsedCar',
        [Link] nvarchar(300) NULL,
        [IsRead] bit NOT NULL DEFAULT 0,
        [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
        CONSTRAINT [PK_AdminNotifications] PRIMARY KEY ([Id])
    );
    CREATE INDEX [IX_AdminNotifications_IsRead] ON [AdminNotifications] ([IsRead]);
END
");

                AddColumnIfMissing(db, "UsedCarListings", "CurrentOfferPrice", "decimal(18,0) NULL");
                AddColumnIfMissing(db, "UsedCarListings", "CurrentOfferPercent", "decimal(9,2) NULL");
                AddColumnIfMissing(db, "UsedCarListings", "CurrentOfferBy", "nvarchar(20) NULL");

                // Chuyển dữ liệu trạng thái cũ (trước khi có quy trình deal giá) sang bộ trạng thái mới,
                // chạy an toàn nhiều lần vì chỉ update đúng các giá trị cũ, không đụng dữ liệu đã ở
                // trạng thái mới.
                db.Database.ExecuteSqlRaw(@"
UPDATE [UsedCarListings] SET [Status] = 'Confirmed' WHERE [Status] = 'Approved';
UPDATE [UsedCarListings] SET [Status] = 'DealFailed' WHERE [Status] = 'Rejected';
");

                // ---- Dọn dẹp: tính năng "Thu mua xe cũ" (TradeIn) đã bị gỡ khỏi code, xoá luôn
                // bảng liên quan nếu còn tồn tại trên database (an toàn chạy lặp lại nhiều lần).
                // Xoá TradeInImages trước vì có khoá ngoại tham chiếu tới TradeInRequests.
                db.Database.ExecuteSqlRaw(@"
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'TradeInImages')
BEGIN
    DROP TABLE [TradeInImages];
END
");
                db.Database.ExecuteSqlRaw(@"
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'TradeInRequests')
BEGIN
    DROP TABLE [TradeInRequests];
END
");

                // ---- Các cột mở rộng cho form đăng bán xe cũ ----
                AddColumnIfMissing(db, "UsedCarListings", "CustomerName", "nvarchar(100) NOT NULL DEFAULT N''");
                AddColumnIfMissing(db, "UsedCarListings", "Phone", "nvarchar(20) NOT NULL DEFAULT N''");
                AddColumnIfMissing(db, "UsedCarListings", "Email", "nvarchar(150) NULL");
                AddColumnIfMissing(db, "UsedCarListings", "Address", "nvarchar(300) NULL");
                AddColumnIfMissing(db, "UsedCarListings", "Version", "nvarchar(80) NULL");
                AddColumnIfMissing(db, "UsedCarListings", "Color", "nvarchar(50) NULL");
                AddColumnIfMissing(db, "UsedCarListings", "LicensePlate", "nvarchar(20) NULL");
                AddColumnIfMissing(db, "UsedCarListings", "Transmission", "nvarchar(30) NULL");
                AddColumnIfMissing(db, "UsedCarListings", "Fuel", "nvarchar(30) NULL");
                AddColumnIfMissing(db, "UsedCarListings", "Condition", "nvarchar(50) NULL");

                // ---- Bổ sung nếu thiếu: cột Bookings.UserId, ContactMessages.UserId/Reply/RepliedAt ----
                db.Database.ExecuteSqlRaw(@"
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Bookings') AND name = 'UserId')
BEGIN
    ALTER TABLE [Bookings] ADD [UserId] int NULL;
    ALTER TABLE [Bookings] ADD CONSTRAINT [FK_Bookings_Users_UserId] FOREIGN KEY ([UserId])
        REFERENCES [Users] ([Id]) ON DELETE SET NULL;
    CREATE INDEX [IX_Bookings_UserId] ON [Bookings] ([UserId]);
END
");
                AddColumnIfMissing(db, "ContactMessages", "UserId", "int NULL");
                AddColumnIfMissing(db, "ContactMessages", "Reply", "nvarchar(3000) NULL");
                AddColumnIfMissing(db, "ContactMessages", "RepliedAt", "datetime2 NULL");
            }
            catch (Exception ex)
            {
                // Không để lỗi vá schema làm sập ứng dụng khi khởi động — ghi log để biết mà xử lý,
                // nhưng vẫn cho ứng dụng chạy tiếp (các bảng cũ vẫn hoạt động bình thường).
                Console.Error.WriteLine("[SchemaPatcher] Lỗi khi vá schema database: " + ex.Message);
            }
        }

        private static void AddColumnIfMissing(AppDbContext db, string table, string column, string definition)
        {
            var sql = $@"
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('{table}') AND name = '{column}')
BEGIN
    ALTER TABLE [{table}] ADD [{column}] {definition};
END";
            db.Database.ExecuteSqlRaw(sql);
        }
    }
}
