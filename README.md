# THINHCAR - ASP.NET Core MVC (Web kinh doanh xe)

Website THINHCAR (kinh doanh xe ô tô) xây dựng bằng **ASP.NET Core 8.0 MVC**, dữ liệu lưu trong **SQLite** qua **Entity Framework Core**.

## Tính năng chính

- **Trang chủ**: danh sách xe, **tìm kiếm & lọc nâng cao** (từ khóa, hãng xe, danh mục, tình trạng mới/cũ, khoảng giá), **sắp xếp** (giá, đời xe), chọn nhiều xe để **so sánh** thông số cạnh nhau.
- **Trang chi tiết xe**: **thư viện nhiều ảnh**, đầy đủ **thông số kỹ thuật** (năm SX, số km, nhiên liệu, hộp số, số chỗ, màu sắc, xuất xứ, tình trạng, trạng thái còn hàng/đang giữ chỗ/đã bán), **công cụ tính trả góp** (trả trước, lãi suất, kỳ hạn), xe cùng phân khúc.
- **Đặt lịch lái thử** và **đặt cọc mua xe** ngay trên trang chi tiết xe.
- **Thu mua & định giá xe cũ**: khách gửi thông tin xe cũ, showroom thẩm định và báo giá qua trang quản trị.
- **Đăng ký / Đăng nhập thật** bằng Cookie Authentication, mật khẩu băm PBKDF2.
- **Phân quyền Admin / Khách hàng**: chỉ tài khoản `Admin` mới vào được `/Admin`.
- **Form Liên hệ** lưu vào hệ thống, quản lý trong trang admin.
- **Trang quản trị (Admin)** dùng giao diện AdminLTE:
  - Tổng quan (thống kê sản phẩm, đơn hàng/lịch hẹn, yêu cầu thu mua xe cũ, liên hệ, tài khoản).
  - Quản lý sản phẩm: thêm/sửa/xóa xe với đầy đủ thông số, **upload nhiều ảnh**, xóa từng ảnh.
  - Đặt lịch & Đơn hàng: xem, cập nhật trạng thái (chờ xử lý/đã xác nhận/hoàn tất/đã hủy), xóa.
  - Thu mua xe cũ: xem yêu cầu, nhập giá báo và cập nhật trạng thái thẩm định.
  - Liên hệ khách hàng: đánh dấu đã đọc / xóa.

## Cách chạy dự án

Yêu cầu: đã cài **.NET 8 SDK** (tải tại https://dotnet.microsoft.com/download) và có kết nối Internet (để tải các gói NuGet Entity Framework Core lần đầu).

```bash
cd ThinhCarWeb
dotnet restore
dotnet run
```

Sau đó mở trình duyệt vào địa chỉ hiển thị trong terminal (thường là `http://localhost:5000` hoặc `http://localhost:5088`).

Lần chạy đầu tiên, hệ thống tự tạo file cơ sở dữ liệu `App_Data/thinhcar.db` (SQLite) và seed sẵn tài khoản Admin + vài xe mẫu.

## Tài khoản quản trị mặc định

- **Email:** `admin@thinhcar.vn`
- **Mật khẩu:** `Admin@123`

Đăng nhập tại trang chủ (nút "Đăng nhập" góc phải) rồi vào menu tài khoản → "Trang quản trị", hoặc truy cập trực tiếp `/Admin/Dashboard`.

Bạn nên đổi mật khẩu admin này sau khi triển khai thật (sửa trực tiếp trong `App_Data/thinhcar.db` hoặc viết thêm chức năng đổi mật khẩu).

## Cấu trúc dự án

```
ThinhCarWeb/
├── Controllers/            Home (trang chủ, chi tiết xe, so sánh), Account, Booking, TradeIn
├── Areas/Admin/             Toàn bộ trang quản trị (yêu cầu quyền Admin)
│   ├── Controllers/         Dashboard, Products, Bookings, TradeIns, Messages
│   └── Views/
├── Models/                   Product, ProductImage, Booking, TradeInRequest, User, ContactMessage...
├── Services/                  Xử lý nghiệp vụ (ProductService, BookingService, TradeInService, UserService, ContactService)
├── Data/
│   ├── AppDbContext.cs        DbContext của Entity Framework Core (SQLite)
│   └── DbSeeder.cs            Seed dữ liệu mẫu + tài khoản admin khi chạy lần đầu
├── Views/                      Giao diện công khai
├── wwwroot/                    CSS/JS/hình ảnh
└── App_Data/thinhcar.db        File cơ sở dữ liệu SQLite — tự tạo khi chạy lần đầu
```

## Ghi chú kỹ thuật

- Dữ liệu chuyển từ file JSON sang **SQLite + Entity Framework Core** (`Microsoft.EntityFrameworkCore.Sqlite`), dùng `Database.EnsureCreated()` để tự tạo schema — không cần cài đặt SQL Server hay chạy migration thủ công.
- Muốn nâng cấp lên SQL Server/PostgreSQL: chỉ cần đổi `UseSqlite(...)` thành `UseSqlServer(...)`/`UseNpgsql(...)` trong `Program.cs` và cài gói NuGet tương ứng.
- Xác thực dùng Cookie Authentication có sẵn trong ASP.NET Core.
- Upload ảnh sản phẩm (nhiều ảnh/xe) được lưu vào `wwwroot/img/uploads/`.
- Công cụ tính trả góp ở trang chi tiết xe chạy bằng JavaScript phía client, chỉ mang tính tham khảo.
