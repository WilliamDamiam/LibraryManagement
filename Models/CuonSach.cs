using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Models
{
    // Model ánh xạ bảng CuonSach trong MySQL
    [Table("CuonSach")]
    public class CuonSach
    {
        // Khóa chính, tự động tăng
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaCuonSach { get; set; }

        // Khóa ngoại liên kết với bảng DauSach
        [Required]
        public int MaDauSach { get; set; }

        // Trạng thái cuốn sách:
        // CON, DANG_MUON, HONG, MAT
        [Required]
        [StringLength(20)]
        public string TrangThai { get; set; } = "CON";

        // Thuộc tính điều hướng đến đầu sách
        [ForeignKey(nameof(MaDauSach))]
        public DauSach? DauSach { get; set; }
    }
}
