
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Models
{
    // Model ánh xạ bảng DauSachTacGia trong MySQL
    // Bảng trung gian liên kết đầu sách và tác giả
    [Table("DauSachTacGia")]

    // Khóa chính kép gồm MaDauSach và MaTacGia
    [PrimaryKey(nameof(MaDauSach), nameof(MaTacGia))]
    public class DauSachTacGia
    {
        // Khóa ngoại liên kết bảng DauSach
        public int MaDauSach { get; set; }

        // Khóa ngoại liên kết bảng TacGia
        public int MaTacGia { get; set; }

        // Thuộc tính điều hướng đến đầu sách
        [ForeignKey(nameof(MaDauSach))]
        public DauSach? DauSach { get; set; }

        // Thuộc tính điều hướng đến tác giả
        [ForeignKey(nameof(MaTacGia))]
        public TacGia? TacGia { get; set; }
    }
}
