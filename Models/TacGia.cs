using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Models
{
    // Model ánh xạ bảng TacGia trong MySQL
    [Table("TacGia")]
    public class TacGia
    {
        // Khóa chính, tự động tăng
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaTacGia { get; set; }

        // Tên tác giả, không được để trống
        [Required]
        [StringLength(100)]
        public string TenTacGia { get; set; } = string.Empty;
    }
}
