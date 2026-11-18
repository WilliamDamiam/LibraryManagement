# LibraryManagement – Hệ thống quản lý thư viện

**Đồ án môn Lập trình cơ sở dữ liệu | Nhóm 1**  
**Trường Đại học Mở Thành phố Hồ Chí Minh**

LibraryManagement là ứng dụng web hỗ trợ quản lý các hoạt động cơ bản của thư viện: danh mục sách, tác giả, từng cuốn sách, độc giả và quá trình mượn/trả. Hệ thống kết hợp **ASP.NET Core MVC** để xây dựng giao diện, **ASP.NET Core Web API** để xử lý yêu cầu dữ liệu, **Entity Framework Core** để làm việc với **MySQL**.

> **Mục tiêu:** Xây dựng một hệ thống quản lý thư viện có giao diện dễ sử dụng, phân quyền người dùng rõ ràng, API có tài liệu và có thể triển khai để giảng viên truy cập, kiểm thử trực tuyến.

## 1. Thông tin nhóm thực hiện

| STT | Họ và tên | MSSV | Vai trò |
|:---:|---|---|---|
| 1 | **Trương Hoàng Vũ** | **2351010250** | Nhóm trưởng |
| 2 | **Võ Nguyễn Vinh Toàn** | **2451012115** | Thành viên |
| 3 | **Nguyễn Đức Thạch** | **2451012096** | Thành viên |

- **Tên đề tài:** Hệ thống quản lý thư viện (LibraryManagement)
- **Nhóm:** 1
- **Môn học:** Lập trình cơ sở dữ liệu
- **Năm thực hiện:** 2026

## 2. Liên kết dự án

- **Mã nguồn GitHub:** https://github.com/WilliamDamiam/LibraryManagement
- **Website đã triển khai:** https://librarymanagement-production-nhom1.up.railway.app/
- **Trang đăng nhập:** https://librarymanagement-production-nhom1.up.railway.app/TaiKhoan/DangNhap
- **Swagger UI:** https://librarymanagement-production-nhom1.up.railway.app/swagger

**Lưu ý:** Trang Swagger trên Railway hoạt động khi phiên bản `Program.cs` đã bật `UseSwagger()` và `UseSwaggerUI()` trong môi trường Production. Một số thao tác thử API yêu cầu đăng nhập và mã chống giả mạo yêu cầu (CSRF token).

## 3. Công nghệ sử dụng

| Thành phần | Công nghệ | Mục đích |
|---|---|---|
| Ngôn ngữ | C# | Xây dựng xử lý phía máy chủ |
| Nền tảng | .NET 10, ASP.NET Core | Nền tảng ứng dụng web |
| Giao diện | ASP.NET Core MVC, Razor Views | Hiển thị và tương tác với người dùng |
| Frontend | HTML, CSS, JavaScript, Bootstrap 5 | Xây dựng giao diện và gọi API |
| API | ASP.NET Core Web API | Cung cấp các endpoint HTTP trả dữ liệu JSON |
| Truy cập dữ liệu | Entity Framework Core, `MySql.EntityFrameworkCore` | Kết nối và thao tác dữ liệu MySQL |
| Cơ sở dữ liệu | MySQL 8 | Lưu trữ dữ liệu thư viện và tài khoản |
| Tài liệu API | Swagger / OpenAPI (Swashbuckle) | Xem và thử nghiệm API |
| Kiểm thử API | Swagger UI, Postman | Gửi yêu cầu HTTP và kiểm tra kết quả |
| IDE | Visual Studio | Lập trình và chạy dự án |
| Quản lý mã nguồn | Git, GitHub | Lưu trữ và quản lý các thay đổi |
| Triển khai | Railway | Chạy ứng dụng và MySQL trực tuyến |

## 4. Chức năng chính

### 4.1. Đăng ký, đăng nhập và phân quyền

- Đăng ký tài khoản với tên đăng nhập, email và mật khẩu.
- Đăng nhập và đăng xuất bằng **Cookie Authentication**.
- Băm và kiểm tra mật khẩu bằng `PasswordHasher<TaiKhoan>`; không lưu mật khẩu dạng văn bản thuần.
- Tài khoản mới đăng ký có vai trò **Viewer** theo mặc định.
- Phân biệt hai vai trò **Admin** và **Viewer** khi thao tác trên dữ liệu.

| Chức năng | Admin | Viewer |
|---|:---:|:---:|
| Đăng nhập, xem danh sách, tìm kiếm, xem chi tiết | ✅ | ✅ |
| Thêm, sửa, xóa dữ liệu qua các API quản lý | ✅ | ❌ |
| Thực hiện nghiệp vụ mượn / trả sách | ✅ | ❌ |

> Quyền được kiểm tra tại phía máy chủ. Việc ẩn nút thao tác trên giao diện chỉ nhằm cải thiện trải nghiệm, không thay thế kiểm tra phân quyền tại API.

### 4.2. Quản lý thư viện

- **Thể loại:** Xem danh sách, tìm kiếm, thêm, sửa và xóa thể loại theo quyền được cấp.
- **Tác giả:** Quản lý thông tin tác giả.
- **Đầu sách:** Quản lý tựa sách, thể loại, thông tin xuất bản và tác giả liên quan.
- **Cuốn sách:** Theo dõi từng bản sách vật lý và trạng thái như còn, đang mượn, hỏng hoặc mất.
- **Độc giả:** Quản lý thông tin người đọc.
- **Mượn / trả:** Lập phiếu mượn, quản lý các cuốn được mượn, ghi nhận trả sách và tính tiền phạt theo xử lý nghiệp vụ.
- **Thống kê:** Xem số liệu tổng quan thư viện và danh sách mượn quá hạn.

### 4.3. Web API

Các nhóm endpoint được tổ chức trong `Controllers/api/`:

| Nhóm API | Đường dẫn chính | Công việc |
|---|---|---|
| Thể loại | `/api/theloai` | Quản lý thể loại |
| Tác giả | `/api/tacgia` | Quản lý tác giả |
| Đầu sách | `/api/dausach` | Quản lý đầu sách |
| Cuốn sách | `/api/cuonsach` | Quản lý cuốn sách |
| Độc giả | `/api/docgia` | Quản lý độc giả |
| Phiếu mượn | `/api/phieumuon` | Mượn và trả sách |
| Thống kê | `/api/thongke` | Tổng quan và quá hạn |

API hỗ trợ các HTTP method phù hợp với từng nghiệp vụ, chẳng hạn `GET`, `POST`, `PUT` và `DELETE`. Kết quả thành công hoặc thất bại được phản hồi bằng HTTP status code và nội dung tương ứng.

## 5. Kiến trúc và cấu trúc mã nguồn

Dự án tổ chức theo mô hình **MVC kết hợp phân lớp**, tách giao diện, xử lý nghiệp vụ và truy cập dữ liệu.

```text
LibraryManagement/
├── Controllers/
│   ├── api/                  # Web API controllers
│   └── ...                   # MVC controllers
├── Data/
│   └── LibraryDbContext.cs   # EF Core DbContext
├── DTO/                      # Dữ liệu yêu cầu / phản hồi API
├── Models/                   # Mô hình dữ liệu
├── Services/                 # Xử lý nghiệp vụ
├── Views/                    # Giao diện Razor (cshtml)
│   ├── Home/
│   ├── TheLoai/
│   ├── TacGia/
│   ├── DauSach/
│   ├── CuonSach/
│   ├── DocGia/
│   ├── PhieuMuon/
│   ├── TaiKhoan/
│   └── Shared/
├── wwwroot/                  # CSS, JavaScript, Bootstrap và tài nguyên tĩnh
├── Properties/
│   └── launchSettings.json   # Cấu hình chạy local
├── appsettings.json          # Cấu hình không chứa mật khẩu
├── Program.cs                # Đăng ký dịch vụ, middleware, route
├── LibraryManagement.csproj  # Cấu hình project và NuGet
└── README.md
```

**Luồng xử lý cơ bản:** Giao diện Razor/JavaScript → MVC Controller hoặc API Controller → Service → `LibraryDbContext` (EF Core) → MySQL.

## 6. Thiết kế cơ sở dữ liệu

Hệ thống sử dụng **9 bảng**:

| Bảng | Nội dung |
|---|---|
| `TheLoai` | Danh mục thể loại |
| `TacGia` | Thông tin tác giả |
| `DauSach` | Thông tin đầu sách |
| `DauSachTacGia` | Liên kết nhiều-nhiều giữa đầu sách và tác giả |
| `CuonSach` | Các cuốn sách vật lý và trạng thái |
| `DocGia` | Thông tin độc giả |
| `PhieuMuon` | Thông tin phiếu mượn |
| `ChiTietMuon` | Các cuốn sách trong mỗi phiếu mượn và thông tin trả/phạt |
| `TaiKhoan` | Thông tin đăng nhập, mật khẩu băm và vai trò |

Một bộ dữ liệu minh họa đã được chuẩn bị để kiểm thử các chức năng quản lý và mượn/trả. **Các tệp SQL khởi tạo không được đưa kèm repository này**; người chạy tại máy riêng cần có bộ script tạo bảng và dữ liệu mẫu do nhóm cung cấp.

## 7. Hướng dẫn cài đặt và chạy trên máy cá nhân

### 7.1. Yêu cầu

- Windows với **Visual Studio** có workload **ASP.NET and web development**, hoặc máy đã cài **.NET SDK 10**.
- **MySQL 8** đang hoạt động.
- MySQL Workbench hoặc công cụ quản trị MySQL tương đương.
- Git (nếu clone bằng lệnh).

### 7.2. Lấy mã nguồn

```bash
git clone https://github.com/WilliamDamiam/LibraryManagement.git
cd LibraryManagement
```

Nếu repository đang ở chế độ **Private**, người tải cần được cấp quyền trên GitHub.

### 7.3. Khởi tạo cơ sở dữ liệu

1. Mở MySQL Workbench và kết nối đến MySQL trên máy.
2. Chạy script tạo 8 bảng nghiệp vụ và dữ liệu mẫu; tiếp theo chạy script tạo bảng `TaiKhoan`.
3. Khi chạy local, sử dụng database **`QLThuVien`** (hoặc tên khác nếu đã điều chỉnh chuỗi kết nối và script cho thống nhất).
4. Kiểm tra kết quả bằng lệnh:

```sql
USE QLThuVien;
SHOW TABLES;
```

**Chú ý:** Trong các script SQL gốc có thể có lệnh tạo database hoặc tài khoản MySQL dành cho môi trường khác. Cần kiểm tra câu `USE`, `CREATE USER` và `GRANT` trước khi chạy. Không chạy lại dữ liệu mẫu trên database đã có dữ liệu để tránh lỗi trùng hoặc sai khóa ngoại.

### 7.4. Cấu hình chuỗi kết nối bằng User Secrets

Dự án đọc cấu hình `ConnectionStrings:DefaultConnection`. Trên máy cá nhân, khuyến nghị dùng **.NET User Secrets** thay vì ghi mật khẩu trong `appsettings.json`.

Trong thư mục chứa `LibraryManagement.csproj`, chạy:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=127.0.0.1;Port=3306;Database=QLThuVien;User=YOUR_MYSQL_USER;Password=YOUR_MYSQL_PASSWORD;"
```

Thay `YOUR_MYSQL_USER` và `YOUR_MYSQL_PASSWORD` bằng thông tin MySQL của máy. Cũng có thể mở **Visual Studio → nhấp phải project → Manage User Secrets** để thiết lập cấu hình này.

**Không commit mật khẩu, private key, tệp `.env` hoặc chuỗi kết nối có thông tin nhạy cảm lên GitHub.**

### 7.5. Restore và chạy ứng dụng

```bash
dotnet restore
dotnet run --launch-profile https
```

Theo cấu hình launch profile của dự án, các địa chỉ local dự kiến là:

- **Website:** https://localhost:7226
- **Swagger UI:** https://localhost:7226/swagger

Nếu dùng Visual Studio, có thể mở solution/project, chọn profile **https** rồi nhấn **F5** hoặc **Ctrl + F5**.

## 8. Triển khai trên Railway

Phiên bản trực tuyến gồm **hai service** trong cùng một Railway project:

1. **LibraryManagement:** ứng dụng ASP.NET Core được kết nối từ repository GitHub.
2. **MySQL:** dịch vụ cơ sở dữ liệu độc lập, sử dụng private network của Railway.

### 8.1. Biến môi trường của service LibraryManagement

Thiết lập trong **Railway → LibraryManagement → Variables**:

| Tên biến | Giá trị / ý nghĩa |
|---|---|
| `ConnectionStrings__DefaultConnection` | Chuỗi kết nối MySQL được cấu hình qua biến tham chiếu Railway |
| `ASPNETCORE_FORWARDEDHEADERS_ENABLED` | `true`, hỗ trợ xử lý giao thức gốc khi chạy sau proxy |
| `PORT` | Cổng do môi trường triển khai cung cấp (khi có) |

Ví dụ giá trị kết nối qua private network:

```text
Server=${{MySQL.MYSQLHOST}};Port=${{MySQL.MYSQLPORT}};Database=${{MySQL.MYSQLDATABASE}};User=${{MySQL.MYSQLUSER}};Password=${{MySQL.MYSQLPASSWORD}};
```

Railway xử lý các tham chiếu này tại môi trường triển khai. **Không sao chép mật khẩu thật vào README.**

### 8.2. Chuẩn bị database Railway

- Tạo MySQL service trong cùng project.
- Kết nối vào database bằng công cụ quản trị phù hợp và import script của nhóm vào đúng schema do Railway cấp (ví dụ `railway`).
- Đảm bảo schema mà ứng dụng sử dụng trong chuỗi kết nối cũng chính là nơi đã import đủ 9 bảng.
- Sau khi import, kiểm thử đăng nhập và các chức năng CRUD trên website.

Khi repository có commit mới trên nhánh được kết nối và Railway bật tự động triển khai, Railway có thể build/deploy phiên bản cập nhật.

## 9. Hướng dẫn sử dụng và kiểm thử

### 9.1. Tài khoản

1. Mở trang **Đăng ký** để tạo tài khoản mới.
2. Tài khoản đăng ký thông thường được gán quyền **Viewer**.
3. Quyền **Admin** do người quản trị cấu hình trên hệ thống; chỉ cấp cho tài khoản tin cậy.
4. Sau khi đổi vai trò trong database, **đăng xuất và đăng nhập lại** để cookie xác thực nhận quyền mới.

**Repository không công khai tài khoản quản trị hay mật khẩu demo.** Liên hệ nhóm để được cấp thông tin kiểm thử nếu cần.

### 9.2. Kiểm tra các chức năng

- Đăng nhập bằng Viewer: xem được dữ liệu, không thực hiện thao tác ghi.
- Đăng nhập bằng Admin: kiểm tra thêm/sửa/xóa dữ liệu thử nghiệm.
- Tìm kiếm thể loại, tác giả, đầu sách, cuốn sách và độc giả.
- Tạo phiếu mượn, trả sách và xem trạng thái sách sau khi cập nhật.
- Kiểm tra thống kê tổng quan và thông tin sách quá hạn.
- Mở Swagger UI hoặc Postman để kiểm tra phản hồi API và các HTTP status code.

**Lưu ý:** Các Web API được bảo vệ bởi xác thực và phân quyền. Các yêu cầu thay đổi dữ liệu có thể cần cookie đăng nhập hợp lệ cùng anti-forgery token; việc mở được Swagger UI không có nghĩa người chưa đăng nhập được phép sửa dữ liệu.

## 10. Lưu ý bảo mật và phạm vi đồ án

- Sử dụng `PasswordHasher` để lưu mật khẩu ở dạng băm.
- Áp dụng **Cookie Authentication** và phân quyền **Admin/Viewer**.
- Sử dụng **Anti-Forgery Token** để hỗ trợ bảo vệ các yêu cầu thay đổi dữ liệu.
- Không đưa mật khẩu MySQL, khóa bí mật, thông tin tài khoản demo hoặc dữ liệu cá nhân thật vào repository công khai.
- Hệ thống được xây dựng phục vụ **học tập và trình bày đồ án môn học**. Nếu đưa vào sử dụng thực tế, cần tiếp tục đánh giá bảo mật, quản lý quyền, giám sát, sao lưu và vận hành.

---

**Nhóm 1 – LibraryManagement | Đồ án Lập trình cơ sở dữ liệu | 2026**
