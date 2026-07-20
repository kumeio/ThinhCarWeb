-- ============================================================================
-- ============================================================================
-- LƯU Ý: Kể từ bản cập nhật này, việc bổ sung bảng/cột còn thiếu đã được TỰ ĐỘNG
-- HÓA trong code (xem Data/SchemaPatcher.cs, được gọi mỗi lần ứng dụng khởi động).
-- Bạn KHÔNG cần chạy file này thủ công nữa — chỉ cần deploy code mới và khởi động
-- lại ứng dụng. File này được giữ lại để tham khảo / chạy tay trong trường hợp cần
-- thiết (ví dụ ứng dụng không có quyền ALTER TABLE trên gói hosting).
-- ============================================================================

-- CHẠY FILE NÀY THỦ CÔNG nếu database đã tồn tại từ trước (vd. DB trên somee.com)
-- ============================================================================
-- Vì Program.cs dùng Database.EnsureCreated() (không dùng Migrate()), EF Core CHỈ
-- tự tạo bảng khi database còn HOÀN TOÀN TRỐNG. Nếu bạn đã chạy app trước đó và
-- database đã có sẵn các bảng (Products, Users, Bookings...), thì 2 bảng MỚI dưới
-- đây (UsedCarListings, UsedCarImages) cho module "Đăng bán xe cũ" sẽ KHÔNG được
-- tự động tạo. Hãy chạy đoạn SQL này 1 lần trên SQL Server (somee.com control panel
-- / SSMS / Azure Data Studio) để bổ sung 2 bảng đó.
--
-- Nếu bạn đang chạy DB lần đầu tiên (database trống hoàn toàn), KHÔNG cần chạy file
-- này — EnsureCreated() sẽ tự tạo đầy đủ mọi bảng bao gồm cả 2 bảng bên dưới.
-- ============================================================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'UsedCarListings')
BEGIN
    CREATE TABLE [UsedCarListings] (
        [Id] int NOT NULL IDENTITY(1,1),
        [UserId] int NOT NULL,
        [CarName] nvarchar(150) NOT NULL,
        [Brand] nvarchar(80) NOT NULL,
        [Year] int NOT NULL,
        [Mileage] int NOT NULL,
        [Description] nvarchar(2000) NOT NULL,
        [AskingPrice] decimal(18,0) NULL,
        [Status] nvarchar(max) NOT NULL,
        [RejectReason] nvarchar(500) NULL,
        [ProductId] int NULL,
        [CreatedAt] datetime2 NOT NULL,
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
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'UsedCarImages')
BEGIN
    CREATE TABLE [UsedCarImages] (
        [Id] int NOT NULL IDENTITY(1,1),
        [UsedCarListingId] int NOT NULL,
        [ImageUrl] nvarchar(max) NOT NULL,
        [SortOrder] int NOT NULL,
        CONSTRAINT [PK_UsedCarImages] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UsedCarImages_UsedCarListings_UsedCarListingId] FOREIGN KEY ([UsedCarListingId])
            REFERENCES [UsedCarListings] ([Id]) ON DELETE CASCADE
    );

    CREATE INDEX [IX_UsedCarImages_UsedCarListingId] ON [UsedCarImages] ([UsedCarListingId]);
END
GO

-- ============================================================================
-- KIỂM TRA THÊM: bảng News và cột Bookings.UserId
-- ============================================================================
-- File Migrations/20260718083312_InitialCreate.cs hiện KHÔNG có bảng "News" và
-- KHÔNG có cột "UserId" trong bảng "Bookings", dù code C# (News.cs, Booking.cs,
-- DashboardController...) đã dùng cả hai. Đây rất có thể là nguyên nhân của lỗi
-- "một số chức năng chưa chạy đúng" (mục 4 trong yêu cầu) nếu database đã được
-- tạo trước khi 2 phần này được thêm vào code. Đoạn dưới đây bổ sung nếu thiếu.
-- ============================================================================

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Bookings') AND name = 'UserId')
BEGIN
    ALTER TABLE [Bookings] ADD [UserId] int NULL;
    ALTER TABLE [Bookings] ADD CONSTRAINT [FK_Bookings_Users_UserId] FOREIGN KEY ([UserId])
        REFERENCES [Users] ([Id]) ON DELETE SET NULL;
    CREATE INDEX [IX_Bookings_UserId] ON [Bookings] ([UserId]);
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'News')
BEGIN
    CREATE TABLE [News] (
        [Id] int NOT NULL IDENTITY(1,1),
        [Title] nvarchar(200) NOT NULL,
        [Thumbnail] nvarchar(300) NOT NULL,
        [Summary] nvarchar(500) NOT NULL,
        [Content] nvarchar(max) NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_News] PRIMARY KEY ([Id])
    );
END
GO

-- ============================================================================
-- Bảng Notifications (hệ thống thông báo cho khách hàng - mục 17-18) 
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Notifications')
BEGIN
    CREATE TABLE [Notifications] (
        [Id] int NOT NULL IDENTITY(1,1),
        [UserId] int NOT NULL,
        [Title] nvarchar(150) NOT NULL,
        [Message] nvarchar(500) NOT NULL,
        [Type] nvarchar(30) NOT NULL,
        [Link] nvarchar(300) NULL,
        [IsRead] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Notifications] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Notifications_Users_UserId] FOREIGN KEY ([UserId])
            REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );

    CREATE INDEX [IX_Notifications_UserId_IsRead] ON [Notifications] ([UserId], [IsRead]);
END
GO

-- ============================================================================
-- Cột mới trên bảng ContactMessages (mục 20 - trả lời câu hỏi + thông báo)
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('ContactMessages') AND name = 'UserId')
BEGIN
    ALTER TABLE [ContactMessages] ADD [UserId] int NULL;
    ALTER TABLE [ContactMessages] ADD CONSTRAINT [FK_ContactMessages_Users_UserId]
        FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE SET NULL;
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('ContactMessages') AND name = 'Reply')
BEGIN
    ALTER TABLE [ContactMessages] ADD [Reply] nvarchar(3000) NULL;
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('ContactMessages') AND name = 'RepliedAt')
BEGIN
    ALTER TABLE [ContactMessages] ADD [RepliedAt] datetime2 NULL;
END
GO
