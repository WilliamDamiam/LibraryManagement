using LibraryManagement.Data;
using LibraryManagement.DTOs;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Services
{
    public class TaiKhoanService
    {
        private readonly LibraryDbContext _context;
        private readonly IPasswordHasher<TaiKhoan> _passwordHasher;

        public TaiKhoanService(
            LibraryDbContext context,
            IPasswordHasher<TaiKhoan> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        // Đăng ký tài khoản mới
        public async Task<(bool ThanhCong, string ThongBao)> DangKyAsync(DangKyRequest request)
        {
            string tenDangNhap = request.TenDangNhap.Trim();
            string email = request.Email.Trim();

            if (tenDangNhap.Length < 3)
                return (false, "Tên đăng nhập phải có ít nhất 3 ký tự!");

            bool trungTen = await _context.TaiKhoan
                .AnyAsync(x => x.TenDangNhap == tenDangNhap);

            if (trungTen)
                return (false, "Tên đăng nhập đã tồn tại!");

            bool trungEmail = await _context.TaiKhoan
                .AnyAsync(x => x.Email == email);

            if (trungEmail)
                return (false, "Email đã được sử dụng!");

            var taiKhoan = new TaiKhoan
            {
                TenDangNhap = tenDangNhap,
                Email = email,
                VaiTro = "Viewer",
                DangHoatDong = true
            };

            // Băm mật khẩu trước khi lưu vào MySQL
            taiKhoan.MatKhauHash = _passwordHasher
                .HashPassword(taiKhoan, request.MatKhau);

            _context.TaiKhoan.Add(taiKhoan);
            await _context.SaveChangesAsync();

            return (true, "Đăng ký tài khoản thành công!");
        }

        // Xác thực thông tin đăng nhập
        public async Task<TaiKhoan?> DangNhapAsync(DangNhapRequest request)
        {
            string tenDangNhap = request.TenDangNhap.Trim();

            var taiKhoan = await _context.TaiKhoan
                .FirstOrDefaultAsync(x =>
                    x.TenDangNhap == tenDangNhap &&
                    x.DangHoatDong);

            if (taiKhoan == null)
                return null;

            var ketQua = _passwordHasher.VerifyHashedPassword(
                taiKhoan,
                taiKhoan.MatKhauHash,
                request.MatKhau
            );

            if (ketQua == PasswordVerificationResult.Failed)
                return null;

            return taiKhoan;
        }

        public Task<string?> LayVaiTroDangHoatDongAsync(int maTaiKhoan)
        {
            return _context.TaiKhoan.AsNoTracking()
                .Where(t => t.MaTaiKhoan == maTaiKhoan && t.DangHoatDong)
                .Select(t => t.VaiTro)
                .FirstOrDefaultAsync();
        }
    }
}
