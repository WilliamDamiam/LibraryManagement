using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.DTOs
{
    // Dữ liệu đăng ký tài khoản
    public class DangKyRequest
    {
        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập!")]
        [StringLength(50, MinimumLength = 3)]
        public string TenDangNhap { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập email!")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ!")]
        [StringLength(150, ErrorMessage = "Email tối đa 150 ký tự!")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu!")]
        [StringLength(100, MinimumLength = 8)]
        public string MatKhau { get; set; } = string.Empty;

        [Required]
        [Compare("MatKhau",
            ErrorMessage = "Mật khẩu xác nhận không khớp!")]
        public string XacNhanMatKhau { get; set; } = string.Empty;
    }

    // Dữ liệu đăng nhập
    public class DangNhapRequest
    {
        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập!")]
        public string TenDangNhap { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu!")]
        public string MatKhau { get; set; } = string.Empty;
    }
}
