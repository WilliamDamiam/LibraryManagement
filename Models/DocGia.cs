using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Models
{
    // Model ánh xạ bảng DocGia trong MySQL
    [Table("DocGia")]
    public class DocGia
    {
        // Khóa chính, tự động tăng
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaDocGia { get; set; }

        // Họ và tên độc giả
        [Required]
        [StringLength(100)]
        public string HoTen { get; set; } = string.Empty;

        // Số điện thoại, có thể để trống
        [StringLength(15)]
        public string? SoDienThoai { get; set; }

        // Địa chỉ, có thể để trống
        [StringLength(200)]
        public string? DiaChi { get; set; }

        // Email, có thể để trống
        [StringLength(150)]
        [EmailAddress]
        public string? Email { get; set; }

        // Trạng thái hoạt động của độc giả
        public bool DangHoatDong { get; set; } = true;
    }
}
