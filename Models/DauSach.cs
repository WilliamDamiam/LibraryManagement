using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Models
{
    // Model ánh xạ bảng DauSach trong MySQL
    [Table("DauSach")]
    public class DauSach
    {
        // Khóa chính, tự động tăng
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaDauSach { get; set; }

        // Tên đầu sách
        [Required]
        [StringLength(200)]
        public string TenDauSach { get; set; } = string.Empty;

        // Khóa ngoại liên kết với bảng TheLoai
        [Required]
        public int MaTheLoai { get; set; }

        // Năm xuất bản, có thể để trống
        [Column(TypeName = "smallint unsigned")]
        public ushort? NamXuatBan { get; set; }

        // Mã ISBN, có thể để trống
        [StringLength(20)]
        public string? ISBN { get; set; }

        // Trạng thái sử dụng của đầu sách
        public bool DangSuDung { get; set; } = true;

        // Thuộc tính điều hướng đến bảng TheLoai
        [ForeignKey(nameof(MaTheLoai))]
        public TheLoai? TheLoai { get; set; }
    }
}
