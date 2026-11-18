using LibraryManagement.Data;
using LibraryManagement.Models;
using LibraryManagement.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT");

if (!string.IsNullOrWhiteSpace(port))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}

// Cho phép sử dụng MVC Controller và Razor Views
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(
        new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute()
    );
});


// Quản lý thể loại
builder.Services.AddScoped<TheLoaiService>();

// Quản lý tác giả
builder.Services.AddScoped<TacGiaService>();

// Quản lý đầu sách
builder.Services.AddScoped<DauSachService>();

// Quản lý cuốn sách
builder.Services.AddScoped<CuonSachService>();

// Quản lý độc giả
builder.Services.AddScoped<DocGiaService>();

// Quản lý phiếu mượn và trả sách
builder.Services.AddScoped<PhieuMuonService>();

// Thống kê thư viện
builder.Services.AddScoped<ThongKeService>();

// Quản lý tài khoản và xử lý mật khẩu
builder.Services.AddScoped<IPasswordHasher<TaiKhoan>, PasswordHasher<TaiKhoan>>();
builder.Services.AddScoped<TaiKhoanService>();

// Lấy chuỗi kết nối từ cấu hình hoặc User Secrets
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

// Đăng ký Entity Framework Core với MySQL
builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseMySQL(connectionString!));

// Hỗ trợ phát hiện các API endpoint
builder.Services.AddEndpointsApiExplorer();

// Đăng ký Swagger Generator
builder.Services.AddSwaggerGen();

// Cấu hình đăng nhập bằng Cookie Authentication
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        // Đường dẫn đăng nhập và trang từ chối quyền
        options.LoginPath = "/TaiKhoan/DangNhap";
        options.AccessDeniedPath = "/TaiKhoan/TuChoi";

        // Thiết lập bảo mật Cookie
        options.Cookie.Name = "LibraryManagement.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;

        // Thời gian tồn tại của phiên đăng nhập
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;

        // Kết thúc phiên cũ nếu tài khoản bị khóa hoặc thay đổi vai trò.
        options.Events.OnValidatePrincipal = async context =>
        {
            string? ma = context.Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            string? vaiTroTrongCookie = context.Principal?.FindFirst(ClaimTypes.Role)?.Value;
            string? vaiTroHienTai = null;

            if (int.TryParse(ma, out int maTaiKhoan))
            {
                var taiKhoanService = context.HttpContext.RequestServices
                    .GetRequiredService<TaiKhoanService>();
                vaiTroHienTai = await taiKhoanService.LayVaiTroDangHoatDongAsync(maTaiKhoan);
            }

            if (vaiTroHienTai != null && vaiTroHienTai == vaiTroTrongCookie)
                return;

            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(context.Scheme.Name);
        };
    });

// Đăng ký dịch vụ phân quyền cho hệ thống
// Phải đăng ký trước builder.Build()
builder.Services.AddAuthorization(options =>
{
    // Chính sách phân quyền các Web API thư viện
    options.AddPolicy("ThuVienApi", policy =>
    {
        // Bắt buộc phải đăng nhập
        policy.RequireAuthenticatedUser();

        // Kiểm tra quyền theo HTTP Method
        policy.RequireAssertion(context =>
        {
            if (context.Resource is not HttpContext http)
                return false;

            string method = http.Request.Method;

            // Admin và Viewer đều được xem dữ liệu
            if (HttpMethods.IsGet(method) ||
                HttpMethods.IsHead(method))
            {
                return true;
            }

            // Chỉ Admin được thêm, sửa, xóa, mượn/trả
            return context.User.IsInRole("Admin");
        });
    });
});

// Hoàn tất đăng ký Service và tạo ứng dụng
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    // Xử lý lỗi khi chạy Production
    app.UseExceptionHandler("/Home/Error");

    // Bật HTTP Strict Transport Security
    app.UseHsts();
}

// Chuyển HTTP sang HTTPS
app.UseHttpsRedirection();

// Cấu hình định tuyến
app.UseRouting();

// Xác thực người dùng trước khi kiểm tra quyền truy cập
// Middleware này đọc Cookie và xác định tài khoản đang đăng nhập
app.UseAuthentication();

// Kiểm tra quyền truy cập sau khi đã xác thực tài khoản
// Admin và Viewer được kiểm tra theo chính sách đã đăng ký
app.UseAuthorization();

// Trên Railway, chỉ bật Swagger khi cấu hình Swagger__Enabled=true.
if (app.Environment.IsDevelopment() || builder.Configuration.GetValue<bool>("Swagger:Enabled"))
{
    if (!app.Environment.IsDevelopment())
    {
        app.Use(async (context, next) =>
        {
            if (context.Request.Path.StartsWithSegments("/swagger")
                && !context.User.IsInRole("Admin"))
            {
                if (context.User.Identity?.IsAuthenticated == true)
                    await context.ForbidAsync();
                else
                    await context.ChallengeAsync();

                return;
            }

            await next();
        });
    }

    app.UseSwagger();
    app.UseSwaggerUI();
}

// Cho phép truy cập tài nguyên tĩnh
app.MapStaticAssets();

// Trang mặc định: Home/Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// API tạm thời chỉ sử dụng khi phát triển
if (app.Environment.IsDevelopment())
{
    app.MapGet("/test-db", async (LibraryDbContext db) =>
    {
        // Lấy danh sách thể loại từ MySQL
        var danhSach = await db.TheLoai
            .OrderBy(t => t.MaTheLoai)
            .ToListAsync();

        // Trả kết quả JSON
        return Results.Ok(danhSach);
    })
    .WithTags("Kiểm tra hệ thống");
}

// Kích hoạt các API được khai báo bằng [Route]
// Áp dụng phân quyền cho các API dùng Attribute Routing
app.MapControllers()
   .RequireAuthorization("ThuVienApi");

// Khởi chạy ứng dụng
app.Run();
