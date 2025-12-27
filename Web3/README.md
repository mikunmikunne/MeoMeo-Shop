# MeoMeoShop (Web3) — Hướng dẫn ngắn

Tổng quan
- Ứng dụng Razor Pages + MVC (ASP.NET Core, .NET 8) — mẫu web shop nhỏ (danh sách sản phẩm, chi tiết sản phẩm, khu vực quản trị).
- Sử dụng ASP.NET Core Identity với lớp người dùng tùy chỉnh `AppUser`.
- Mục đích: làm dự án demo / starter cho cửa hàng trực tuyến, hỗ trợ CRUD sản phẩm, phân loại, đơn hàng cơ bản và xác thực người dùng.

Yêu cầu
- .NET 8 SDK
- SQL Server (hoặc chỉnh `connection string` cho provider khác)
- Visual Studio 2022 (khuyến nghị) hoặc VS Code

Chạy ứng dụng (nhanh)
1. Cấu hình connection string `Web3IdentityContextConnection` trong `appsettings.json`.
2. Chạy migration: __dotnet ef database update__ (hoặc dùng Package Manager Console).
3. Chạy ứng dụng bằng Visual Studio (__Run__) hoặc `dotnet run` từ thư mục dự án.
4. Mở trình duyệt tới `/` để xem cửa hàng, `/Admin` để vào khu vực quản trị.

Cấu trúc chính và vai trò các file quan trọng
- `Program.cs`
  - Khởi tạo ứng dụng, đăng ký dịch vụ, cấu hình EF Core (`AppDBContext`) và Identity (`AddDefaultIdentity<AppUser>`), cấu hình routing.

- `AppData/`
  - `AppUser.cs` — lớp người dùng tùy chỉnh kế thừa `IdentityUser`. Thêm `FullName`, `Address`.
  - `AppDBContext.cs` — `DbContext` kế thừa `IdentityDbContext<AppUser>`, khai báo `DbSet<Product>`, `Category`, `Order`, `OrderProduct`.
  - `Migrations/` — các migration EF Core (ví dụ: thêm cột `FullName`, `Address` vào `AspNetUsers`).

- `Areas/Identity/Pages/Account/`
  - Razor Pages của Identity (Login, Register, ...). LƯU Ý: phải dùng cùng kiểu user `AppUser` với cấu hình trong `Program.cs`.

- `Controllers/`
  - `UserController.cs` — controller tùy chỉnh xử lý `Register`, `Login`, `Logout` sử dụng `UserManager<AppUser>` và `SignInManager<AppUser>`. Hiện có luồng xác thực riêng (khác với Identity area).

- `Models/`
  - `Product.cs` — model sản phẩm (Id, Name, Description, Price, ImageUrl, CategoryId). `Images` được đánh dấu `[NotMapped]` phục vụ hiển thị.
  - `Category.cs` — model phân loại sản phẩm.
  - `Order`, `OrderProduct` — model đơn hàng và chi tiết đơn hàng.

- `Views/`
  - `Views/Shared/_Layout.cshtml` — layout chính (header, topbar, gọi component Category).
  - `Views/Shared/_LoginPartial.cshtml` — partial hiển thị liên kết đăng nhập/đăng ký hoặc thông tin người dùng.
  - `Views/Home/Index.cshtml` — trang danh sách sản phẩm (homepage).
  - `Views/Product/Detail.cshtml` — trang chi tiết sản phẩm (hỗ trợ carousel với `Images`).
  - `Views/User/*` — views dùng cho `UserController`.

- `Areas/Admin/`
  - `Areas/Admin/Controllers/ProductsController.cs`, `CategoriesController.cs` — CRUD cho sản phẩm/danh mục (scaffolded).
  - `Areas/Admin/Views/...` — giao diện quản trị.

- `Views/Shared/Components/Category/Default.cshtml`
  - View component hiển thị bộ lọc theo danh mục trong sidebar (gọi từ layout).

Mục mới — Giỏ hàng (Cart)
- Tệp liên quan:
  - `Controllers/CartController.cs` — xử lý hành động giỏ hàng (xem giỏ, thêm/xóa mục, checkout, hiển thị hóa đơn).
  - `Models/Cart.cs` — model giỏ hàng, các phương thức trợ giúp (tính tổng, cập nhật số lượng...).
  - `Views/Cart/Index.cshtml` — trang tổng quan giỏ hàng.
  - `Views/Cart/Cart.cshtml` — partial hoặc component hiển thị giỏ hàng 
  - `Views/Cart/Checkout.cshtml` — trang biểu mẫu, hóa đơn thanh toán.
  - `Views/Cart/Receipt.cshtml` — trang hiển thị lời cảm ơn sau khi đặt hàng thành công.

Ghi chú về luồng xác thực
- Hiện có hai luồng: Identity Razor Pages trong `Areas/Identity` và `UserController`. Nên chuẩn hóa chỉ dùng một luồng (khuyến nghị: Razor Pages Identity) để tránh xung đột (ví dụ: `RequireConfirmedAccount`).

Kiểm tra nhanh sau khi chạy
- Đảm bảo mọi trang/handler liên quan Identity dùng `AppUser`.
- Quyết định luồng xác thực duy nhất (Razor Pages Identity khuyến nghị).
- Kiểm tra bảng `AspNetUsers` đã có cột `FullName` và `Address`.
- Kiểm tra thư mục `~/assets/` và `~/img/` có file cần thiết; đảm bảo CDN script/style có thể truy cập.

Gợi ý cải tiến tiếp theo
- Chuẩn hóa một luồng xác thực (dùng Identity Razor Pages).
- Sửa `Views/Shared/_LoginPartial.cshtml` nếu có lỗi Razor/markup.
- Thêm seed dữ liệu (sản phẩm + tài khoản admin).
- Dùng ViewModel/DTO cho form admin để tránh overposting và hỗ trợ upload ảnh.
- Thêm hướng dẫn deploy (connection string, biến môi trường).

Vị trí để bắt đầu xem mã (quick links)
- `Program.cs`
- `AppData/AppUser.cs`, `AppData/AppDBContext.cs`, `Areas/Identity/Pages/Account/`
- `Views/Shared/_Layout.cshtml`, `Views/Home/Index.cshtml`, `Views/Product/Detail.cshtml`
- `Areas/Admin/Controllers/ProductsController.cs`, `Areas/Admin/Views/Products/*`
- Giỏ hàng: `Controllers/CartController.cs`, `Models/Cart.cs`, `Views/Cart/*`

Nếu bạn muốn, tôi có thể:
- ghi README này vào workspace,
- sửa `Views/Shared/_LoginPartial.cshtml` để hợp lệ,
- hoặc chuyển toàn bộ Identity pages/controllers để dùng `AppUser` tự động.
Chọn hành động bạn muốn tiếp theo.