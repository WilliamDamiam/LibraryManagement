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

        // Các hàm này được gọi bên trong transaction để giữ khóa đến lúc lưu xong.
        public async Task<CuonSach?> KhoaCuonSachAsync(int maCuonSach)
        {
            var danhSach = await CuonSach
                .FromSqlInterpolated(
                    $"SELECT * FROM `CuonSach` WHERE `MaCuonSach` = {maCuonSach} FOR UPDATE")
                .ToListAsync();

            return danhSach.SingleOrDefault();
        }

        public async Task<DocGia?> KhoaDocGiaAsync(int maDocGia)
        {
            var danhSach = await DocGia
                .FromSqlInterpolated(
                    $"SELECT * FROM `DocGia` WHERE `MaDocGia` = {maDocGia} FOR UPDATE")
                .ToListAsync();

            return danhSach.SingleOrDefault();
        }
    }
}
