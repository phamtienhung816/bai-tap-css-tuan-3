# Mộc Bản | Phạm Tiến Hưng • 31241025521

Website văn phòng phẩm của lớp 26C1INF50902701. [Mở cửa hàng](http://mocban31241025521.somee.com/).

## Chức năng
Sáu sản phẩm thuộc ba thể loại. Khách lọc danh mục, xem sản phẩm, thêm vào giỏ, cập nhật số lượng và đặt hàng. Trang quản trị dùng ASP.NET Core Identity và vai trò Admin để quản lý danh mục, giá và ảnh. Checkout ghi thông tin giao hàng, đơn và chi tiết vào SQL Server. Gmail SMTP là tùy chọn.

## Cấu trúc
- SourceCode/31241025521_PhamTienHung — dự án MVC .NET 10, Razor Views, static assets và migrations.
- Report — báo cáo Word và ảnh chụp các bước thực hiện.

## Chạy trên Windows
Cài .NET SDK 10 và SQL Server. Từ thư mục chứa tệp csproj, chạy:

```powershell
dotnet restore
dotnet run --urls http://localhost:5285
```

Mặc định ứng dụng kết nối SQL Server tại localhost bằng Windows Authentication và dùng database MocBan_31241025521. Tài khoản chạy lần đầu cần quyền tạo database, hoặc dùng database đã tạo sẵn và tài khoản được phép áp dụng migrations. Khi Database:Bootstrap bằng true, ứng dụng áp dụng migrations và thêm dữ liệu ban đầu nếu danh mục còn trống. Có thể ghi đè ConnectionStrings__DefaultConnection bằng biến môi trường.

Để tạo quản trị viên mới, đặt Admin__Email và Admin__InitialPassword qua cấu hình riêng trước lần chạy đầu. Mật khẩu phải thỏa chính sách Identity. Sau khi tạo thành công, gỡ giá trị mật khẩu khởi tạo. Hai biến Mail__User và Mail__AppPassword dùng cho Gmail SMTP qua cổng 587. Nếu thiếu cấu hình email, đơn vẫn được lưu và có mã xác nhận.

## Triển khai
Chạy `dotnet publish -c Release -o ../publish /p:UseAppHost=false`. Tải và giải nén nội dung publish ở thư mục gốc website IIS. Đặt riêng cấu hình SQL Server cho môi trường Production trên hosting. Kiểm tra trang chủ tải đủ danh mục. Không đưa cấu hình thật vào Git.


## Báo cáo và thư kiểm thử
Báo cáo có 37 hình theo mẫu BTCN. Ở môi trường Development, đặt Mail__User và Mail__PickupDirectory để ghi thư xác nhận .eml ra một thư mục riêng. Khi kiểm tra Gmail thật, bỏ Mail__PickupDirectory và cấu hình Mail__AppPassword trong môi trường chạy. Website dùng phông Be Vietnam Pro, giấy phép nằm trong wwwroot/fonts.
