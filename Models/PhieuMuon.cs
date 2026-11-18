using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Models
{
    // Model ánh xạ bảng PhieuMuon trong MySQL
    [Table("PhieuMuon")]
    public class PhieuMuon
    {
        // Khóa chính, tự động tăng
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaPhieuMuon { get; set; }

        // Khóa ngoại liên kết với độc giả
        [Required]
        public int MaDocGia { get; set; }

        // Ngày bắt đầu mượn sách
        [Column(TypeName = "date")]
        public DateTime NgayMuon { get; set; }

        // Hạn phải trả sách
        [Column(TypeName = "date")]
        public DateTime HanTra { get; set; }

        // Thuộc tính điều hướng đến độc giả
        [ForeignKey(nameof(MaDocGia))]
        public DocGia? DocGia { get; set; }
    }
}
