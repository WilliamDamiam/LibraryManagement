using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.DTOs
{
    // Dữ liệu nhận từ Postman khi thêm hoặc sửa độc giả
    public class DocGiaRequest
    {
        [Required(ErrorMessage = "Họ tên không được để trống!")]
        [StringLength(100)]
        public string HoTen { get; set; } = string.Empty;

        [StringLength(15)]
        public string? SoDienThoai { get; set; }

        [StringLength(200)]
        public string? DiaChi { get; set; }

        [StringLength(150)]
        [EmailAddress(ErrorMessage = "Email không hợp lệ!")]
        public string? Email { get; set; }

        public bool DangHoatDong { get; set; } = true;
    }

    public class DocGiaResponse
    {
        public int MaDocGia { get; set; }
        public string HoTen { get; set; } = string.Empty;
        public string? SoDienThoai { get; set; }
        public string? DiaChi { get; set; }
        public string? Email { get; set; }
        public bool DangHoatDong { get; set; }
    }
}
