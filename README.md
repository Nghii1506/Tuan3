# Bài Tập Cá Nhân: Xây Dựng Ứng Dụng Web Bán Hàng với ASP.NET Core MVC

## 1. Thông tin sinh viên
- **Họ và tên:** Nguyễn Hoàng Bảo Nghi
- **MSSV:** 31241022898
- **Lớp học phần:** 26C1INF50902701
- **Website triển khai (Somee):** http://ptudw-31241022898.somee.com
- **Repository GitHub:** https://github.com/Nghii1506/Tuan3/tree/MvcMovie_Core

---

## 2. Giới thiệu dự án
Dự án xây dựng ứng dụng web thương mại điện tử cơ bản theo mô hình **ASP.NET Core MVC**, kết hợp **Entity Framework Core** để quản lý cơ sở dữ liệu SQL Server và triển khai thực tế lên hosting **Somee**.

---

## 3. Công nghệ & Môi trường sử dụng
- **Ngôn ngữ & Framework:** C#, ASP.NET Core MVC (.NET SDK)
- **ORM:** Entity Framework Core (Code First)
- **Cơ sở dữ liệu:** Microsoft SQL Server
- **Giao diện:** HTML5, CSS3, Bootstrap, Razor View
- **Công cụ phát triển:** Visual Studio Code / Visual Studio
- **Triển khai (Hosting):** Somee.com

---

## 4. Các chức năng chính
- **Quản lý Sản phẩm & Thể loại (CRUD):** Xem danh sách, thêm mới, chỉnh sửa, xem chi tiết và xóa sản phẩm/thể loại.
- **Upload hình ảnh:** Hỗ trợ tải ảnh sản phẩm lên server và hiển thị trực tiếp trên giao diện.
- **Giỏ hàng (Shopping Cart):** Sử dụng `Session` để thêm, cập nhật số lượng, xóa sản phẩm và hiển thị tóm tắt số lượng trên thanh điều hướng.
- **Đặt hàng (Checkout) & Xác nhận:** Lưu thông tin đơn hàng vào cơ sở dữ liệu và gửi email xác nhận đơn hàng tự động qua SMTP (Gmail App Password).
- **Nhận diện cá nhân:** Tích hợp thông tin bản quyền (`© 2026 – 31241022898 – [Họ và Tên]`) ở phần Footer.

---

## 5. Cấu trúc thư mục
```text
ASP-CORE/
├── README.md                                  # Tài liệu mô tả dự án
├── SourceCode/                                # Mã nguồn dự án ASP.NET Core MVC
│   ├── Controllers/                           # Các bộ điều khiển (Product, Category, Cart, Order...)
│   ├── Models/                                # Các thực thể dữ liệu và DbContext
│   ├── Views/                                 # Giao diện Razor (.cshtml)
│   ├── Extension/                             # Tiện ích mở rộng (SessionExtensions...)
│   ├── wwwroot/                               # Tài nguyên tĩnh (CSS, JS, thư mục ảnh upload)
│   ├── appsettings.example.json               # File cấu hình mẫu (đã ẩn thông tin nhạy cảm)
│   └── Program.cs                             # Cấu hình dịch vụ, Session và Routing
├── Report/
│   └── BaiTap_CaNhan_ASP_CORE_LMS.docx        # File báo cáo chi tiết bài làm
└── images/                                    # Ảnh chụp màn hình minh chứng (nếu có)
