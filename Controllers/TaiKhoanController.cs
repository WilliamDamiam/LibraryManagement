using LibraryManagement.DTOs;
using LibraryManagement.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LibraryManagement.Controllers
{
    public class TaiKhoanController : Controller
    {
        private readonly TaiKhoanService _taiKhoanService;

        public TaiKhoanController(TaiKhoanService taiKhoanService)
        {
            _taiKhoanService = taiKhoanService;
        }

        // Hiển thị trang đăng nhập
        [AllowAnonymous]
        [HttpGet]
        public IActionResult DangNhap(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // Xử lý đăng nhập
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangNhap(
            DangNhapRequest request, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                ViewData["ReturnUrl"] = returnUrl;
                return View(request);
            }

            var taiKhoan = await _taiKhoanService.DangNhapAsync(request);

            if (taiKhoan == null)
            {
                ModelState.AddModelError(
                    "", "Tên đăng nhập hoặc mật khẩu không đúng!");

                ViewData["ReturnUrl"] = returnUrl;
                return View(request);
            }

            // Lưu thông tin người dùng vào Claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,
                    taiKhoan.MaTaiKhoan.ToString()),

                new Claim(ClaimTypes.Name,
                    taiKhoan.TenDangNhap),

                new Claim(ClaimTypes.Email,
                    taiKhoan.Email),

                new Claim(ClaimTypes.Role,
                    taiKhoan.VaiTro)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            // Tạo phiên đăng nhập
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = false
                });

            // Chỉ cho chuyển hướng đến URL nội bộ
            if (!string.IsNullOrEmpty(returnUrl)
                && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        // Hiển thị trang đăng ký
        [AllowAnonymous]
        [HttpGet]
        public IActionResult DangKy()
        {
            return View();
        }

        // Xử lý đăng ký
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangKy(DangKyRequest request)
        {
            if (!ModelState.IsValid)
                return View(request);

            var ketQua = await _taiKhoanService.DangKyAsync(request);

            if (!ketQua.ThanhCong)
            {
                ModelState.AddModelError("", ketQua.ThongBao);
                return View(request);
            }

            TempData["ThongBao"] = ketQua.ThongBao;

            return RedirectToAction(nameof(DangNhap));
        }

        // Đăng xuất
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangXuat()
        {
            // Xóa Cookie xác thực của tài khoản hiện tại
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            // Quay về trang đăng nhập
            return RedirectToAction("DangNhap", "TaiKhoan");
        }



        // Trang không đủ quyền
        [AllowAnonymous]
        [HttpGet]
        public IActionResult TuChoi()
        {
            return StatusCode(
                403, "Bạn không có quyền truy cập chức năng này!");
        }
    }
}