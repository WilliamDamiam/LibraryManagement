using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Models
{
    // Model ánh xạ bảng ChiTietMuon trong MySQL
    [Table("ChiTietMuon")]

    // Khóa chính kép gồm MaPhieuMuon và MaCuonSach
    [PrimaryKey(nameof(MaPhieuMuon), nameof(MaCuonSach))]
    public class ChiTietMuon
    {
        // Khóa ngoại liên kết với phiếu mượn
        public int MaPhieuMuon { get; set; }

        // Khóa ngoại liên kết với cuốn sách
        public int MaCuonSach { get; set; }

        // Ngày trả thực tế
        // NULL nghĩa là độc giả chưa trả sách
        [Column(TypeName = "date")]
        public DateTime? NgayTraThucTe { get; set; }

        // Tiền phạt trả sách quá hạn
        [Range(typeof(decimal), "0", "999999999999")]
        [Column(TypeName = "decimal(12,0)")]
        public decimal TienPhat { get; set; } = 0;

        // Thuộc tính điều hướng đến phiếu mượn
        [ForeignKey(nameof(MaPhieuMuon))]
        public PhieuMuon? PhieuMuon { get; set; }

        // Thuộc tính điều hướng đến cuốn sách
        [ForeignKey(nameof(MaCuonSach))]
        public CuonSach? CuonSach { get; set; }
    }
}
