# MvcMovie – Website Quản lý & Bán Phim (ASP.NET Core MVC)

## Thông tin đồ án

| Mục | Thông tin |
| :--- | :--- |
| **Tên dự án** | MvcMovie – Website Quản lý & Bán Phim (ASP.NET Core MVC) |
| **Sinh viên thực hiện** | Nguyễn Hoàng Khương – MSSV: `88243020270` |
| **Trường** | Trường Đại học Kinh tế TP.HCM (UEH) |
| **Link Demo (Somee)** | http://uehptudw88243020270.somee.com |
| **GitHub Repository** | https://github.com/nhoangkhuong/MvcMovie_Core. |

## Công nghệ sử dụng

- **Framework & Runtime:** .NET 10, ASP.NET Core MVC
- **Truy cập dữ liệu & Xác thực:** Entity Framework Core (Code-First Migrations), ASP.NET Core Identity
- **Cơ sở dữ liệu:** SQL Server (host trên Somee.com)
- **Giao diện:** Bootstrap 5, Bootstrap Icons, CSS tùy biến
- **Dịch vụ khác:** ASP.NET Core Session (`Newtonsoft.Json`), Gmail SMTP (cổng 587, SSL)

## Chức năng chính

- Đăng ký, đăng nhập, đăng xuất và xác thực tài khoản người dùng với ASP.NET Core Identity.
- Quản lý thể loại (`Genres`) và danh mục phim (`Movies`) đầy đủ CRUD, hỗ trợ upload ảnh poster và kiểm tra hợp lệ dữ liệu bằng Custom Validation (`CheckDateGreaterThanTodayAttribute`, `GenreAttribute`).
- Giỏ hàng lưu trữ bằng Session, hỗ trợ thêm/xóa phim, tự động tính tổng tiền và hiển thị tóm tắt số lượng cùng tổng tiền trên thanh điều hướng.
- Đặt hàng (`Checkout`), lưu hóa đơn (`HoaDons`), chi tiết hóa đơn (`ChiTietHoaDons`) và thông tin giao hàng (`ShippingDetails`) vào CSDL SQL Server, đồng thời gửi email xác nhận đơn hàng tự động qua Gmail SMTP.

## Cấu trúc dự án

```text
88243020270_NguyenHoangKhuong/
├── Controllers/                                    # Xử lý luồng nghiệp vụ MVC
│   ├── GenresController.cs                         # CRUD thể loại phim
│   ├── HomeController.cs                           # Trang thông tin chung & Privacy
│   └── MoviesController.cs                         # CRUD phim, upload ảnh, giỏ hàng & Checkout
├── Data/                                           # Ngữ cảnh dữ liệu EF Core
│   └── ApplicationDbContext.cs                     # Khai báo DbSet và IdentityDbContext
├── Extension/                                      # Các lớp tiện ích mở rộng
│   ├── EmailServiceNew.cs                          # Gửi email xác nhận đơn hàng qua Gmail SMTP
│   └── SessionExtensions.cs                        # Lưu/đọc đối tượng JSON trong Session
├── Migrations/                                     # Lịch sử EF Core Code-First Migrations
│   ├── 20261225020155_InitialCreate.cs             # Tạo các bảng ASP.NET Core Identity
│   ├── 20261225022355_MovieHoaDonShipping.cs       # Tạo bảng Genres, Movies, HoaDons, ShippingDetails
│   └── ApplicationDbContextModelSnapshot.cs        # Snapshot mô hình CSDL hiện tại
├── Models/                                         # Các thực thể dữ liệu (Entities & ViewModels)
│   ├── ChiTietHoaDon.cs                            # Chi tiết từng phim trong hóa đơn
│   ├── ErrorViewModel.cs                           # ViewModel hiển thị trang lỗi
│   ├── Genre.cs                                    # Thực thể thể loại phim
│   ├── HoaDon.cs                                   # Thực thể hóa đơn / giỏ hàng
│   ├── Movie.cs                                    # Thực thể phim kèm thuộc tính upload ảnh
│   └── ShippingDetail.cs                           # Thông tin giao hàng khi Checkout
├── Properties/
│   └── launchSettings.json                         # Cấu hình profile chạy local (HTTP/HTTPS)
├── Validation/                                     # Custom Validation Attributes
│   ├── CheckDateGreaterThanTodayAttribute.cs       # Kiểm tra ngày phát hành >= ngày hiện tại
│   └── GenreAttribute.cs                           # Kiểm tra ID thể loại hợp lệ và tồn tại trong DB
├── Views/                                          # Giao diện Razor Views
│   ├── Genres/                                     # Các view CRUD cho thể loại
│   ├── Home/                                       # Các view Index, Privacy
│   ├── Movies/                                     # Index (lưới phim), CRUD, AddToCart, Summary, Checkout
│   └── Shared/                                     # _Layout.cshtml, _LoginPartial.cshtml, Error
├── wwwroot/                                        # Tài nguyên tĩnh (Static Assets)
│   ├── css/site.css                                # Giao diện tùy biến (Navbar, Hero, Movie Cards, Footer)
│   ├── images/                                     # Ảnh poster phim và ảnh mặc định no-image.jpg
│   └── js/site.js                                  # Script phía client
├── 88243020270_NguyenHoangKhuong.csproj            # Cấu hình dự án .NET 10 và các gói NuGet
├── Program.cs                                      # Điểm khởi chạy, cấu hình DI, SQL Server, Session, Routing
└── appsettings.example.json                        # File cấu hình mẫu (không chứa mật khẩu thật)
```

## Hướng dẫn cài đặt & chạy local

### 1. Clone repository

```bash
git clone https://github.com/nhoangkhuong/MvcMovie_Core..git
cd MvcMovie_Core./88243020270_NguyenHoangKhuong
```

### 2. Tạo file cấu hình `appsettings.json`

Sao chép file mẫu `appsettings.example.json` thành `appsettings.json`:

```bash
cp appsettings.example.json appsettings.json
```

Mở `appsettings.json` và điền thông tin thực tế:

- `ConnectionStrings:DefaultConnection`: chuỗi kết nối SQL Server của bạn (kèm `TrustServerCertificate=True`).
- `Email:Address`: địa chỉ Gmail dùng để gửi xác nhận đơn hàng.
- `Email:AppPassword`: mã **App Password** 16 ký tự tạo từ Google Account (sau khi bật xác minh 2 bước).

### 3. Cập nhật cơ sở dữ liệu và khởi chạy ứng dụng

```bash
dotnet ef database update
dotnet run --launch-profile https
```

Sau khi ứng dụng khởi chạy, mở trình duyệt tại địa chỉ HTTPS hiển thị trên terminal (mặc định `https://localhost:7005`).

> **Lưu ý bảo mật:** Không commit file `appsettings.json` chứa mật khẩu CSDL hoặc Gmail App Password lên GitHub. File `.gitignore` của repository đã được cấu hình để bỏ qua `**/appsettings.json` và chỉ giữ lại `appsettings.example.json`.
