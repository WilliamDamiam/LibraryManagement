using Microsoft.EntityFrameworkCore;
using LibraryManagement.Models;

namespace LibraryManagement.Data
{
    // Lop quan ly truy cap co so du lieu MySQL
    public class LibraryDbContext : DbContext
    {
        // Nhan cau hinh ket noi tu Program.cs
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
            : base(options)
        {
        }

        // 1. Bang TheLoai
        public DbSet<TheLoai> TheLoai { get; set; }

        // 2. Bang TacGia
        public DbSet<TacGia> TacGia { get; set; }

        // 3. Bang DauSach
        public DbSet<DauSach> DauSach { get; set; }

        // 4. Bang DauSachTacGia
        public DbSet<DauSachTacGia> DauSachTacGia { get; set; }

        // 5. Bang CuonSach
        public DbSet<CuonSach> CuonSach { get; set; }

        // 6. Bang DocGia
        public DbSet<DocGia> DocGia { get; set; }

        // 7. Bang PhieuMuon
        public DbSet<PhieuMuon> PhieuMuon { get; set; }

        // 8. Bang ChiTietMuon
        public DbSet<ChiTietMuon> ChiTietMuon { get; set; }

        public DbSet<TaiKhoan> TaiKhoan { get; set; }
    }
}
