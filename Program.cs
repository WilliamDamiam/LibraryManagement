using LibraryManagement.Data;
using LibraryManagement.Models;
using LibraryManagement.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);


var port = Environment.GetEnvironmentVariable("PORT");

if (!string.IsNullOrWhiteSpace(port))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}


builder.Services.AddControllersWithViews(options =>
{
    // Tự động kiểm tra Anti-Forgery Token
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
builder.Services.AddScoped<
    IPasswordHasher<TaiKhoan>,
    PasswordHasher<TaiKhoan>>();

builder.Services.AddScoped<TaiKhoanService>();


// Lấy chuỗi kết nối từ cấu hình, User Secrets
// hoặc Environment Variables trên Railway
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

// Đăng ký Entity Framework Core với MySQL
builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseMySQL(connectionString!));


// Phát hiện các API endpoint
builder.Services.AddEndpointsApiExplorer();

// Đăng ký Swagger Generator
builder.Services.AddSwaggerGen();


builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        // Đường dẫn đăng nhập và từ chối truy cập
        options.LoginPath = "/TaiKhoan/DangNhap";
        options.AccessDeniedPath = "/TaiKhoan/TuChoi";

        // Thiết lập bảo mật Cookie
        options.Cookie.Name = "LibraryManagement.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;

        // Thời gian phiên đăng nhập
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });


builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ThuVienApi", policy =>
    {
        // Người dùng bắt buộc phải đăng nhập
        policy.RequireAuthenticatedUser();

        policy.RequireAssertion(context =>
        {
            if (context.Resource is not HttpContext http)
                return false;

            string method = http.Request.Method;

            // Admin và Viewer được xem dữ liệu
            if (HttpMethods.IsGet(method) ||
                HttpMethods.IsHead(method))
            {
                return true;
            }

            // Chỉ Admin được thêm, sửa, xóa
            // và thực hiện nghiệp vụ mượn / trả
            return context.User.IsInRole("Admin");
        });
    });
});



var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    // Trang xử lý lỗi khi chạy Production
    app.UseExceptionHandler("/Home/Error");

    // Bật HTTP Strict Transport Security
    app.UseHsts();
}


// Tạo tài liệu OpenAPI dạng JSON
app.UseSwagger();

// Hiển thị giao diện Swagger UI
app.UseSwaggerUI();



// Chuyển HTTP sang HTTPS
app.UseHttpsRedirection();

// Cấu hình định tuyến
app.UseRouting();

// Xác thực người dùng bằng Cookie
app.UseAuthentication();

// Kiểm tra quyền Admin / Viewer
app.UseAuthorization();

// Cho phép truy cập tài nguyên tĩnh
app.MapStaticAssets();



app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


if (app.Environment.IsDevelopment())
{
    app.MapGet("/test-db", async (LibraryDbContext db) =>
    {
        // Lấy danh sách thể loại từ MySQL
        var danhSach = await db.TheLoai
            .OrderBy(t => t.MaTheLoai)
            .ToListAsync();

        // Trả về JSON
        return Results.Ok(danhSach);
    })
    .WithTags("Kiểm tra hệ thống");
}

app.MapControllers()
   .RequireAuthorization("ThuVienApi");


app.Run();
