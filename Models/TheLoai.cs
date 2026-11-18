using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Models
{
    // Model ánh xạ bảng TheLoai trong MySQL
    [Table("TheLoai")]
    public class TheLoai
    {
        // Khóa chính, tự động tăng
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaTheLoai { get; set; }

        // Tên thể loại sách, không được để trống
        [Required]
        [StringLength(100)]
        public string TenTheLoai { get; set; } = string.Empty;
    }
}
