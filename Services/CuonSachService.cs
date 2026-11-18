using LibraryManagement.Data;
using LibraryManagement.DTOs;
using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Services
{
    public class CuonSachService
    {
        private readonly LibraryDbContext _context;

        public CuonSachService(LibraryDbContext context)
        {
            _context = context;
        }

        // 1. Lấy danh sách cuốn sách kèm tên đầu sách
        public async Task<List<CuonSachResponse>> LayDanhSachAsync()
        {
            return await (
                from c in _context.CuonSach.AsNoTracking()
                join d in _context.DauSach.AsNoTracking()
                    on c.MaDauSach equals d.MaDauSach
                orderby c.MaCuonSach
                select new CuonSachResponse
                {
                    MaCuonSach = c.MaCuonSach,
                    MaDauSach = c.MaDauSach,
                    TenDauSach = d.TenDauSach,
                    TrangThai = c.TrangThai
                }
            ).ToListAsync();
        }

        // 2. Lấy cuốn sách theo mã
        public async Task<CuonSachResponse?> LayTheoMaAsync(int id)
        {
            return await (
                from c in _context.CuonSach.AsNoTracking()
                join d in _context.DauSach.AsNoTracking()
                    on c.MaDauSach equals d.MaDauSach
                where c.MaCuonSach == id
                select new CuonSachResponse
                {
                    MaCuonSach = c.MaCuonSach,
                    MaDauSach = c.MaDauSach,
                    TenDauSach = d.TenDauSach,
                    TrangThai = c.TrangThai
                }
            ).FirstOrDefaultAsync();
        }

        // 3. Thêm cuốn sách mới
        public async Task<CuonSach?> ThemAsync(int maDauSach)
        {
            // Kiểm tra đầu sách tồn tại và đang sử dụng
            bool hopLe = await _context.DauSach
                .AnyAsync(d => d.MaDauSach == maDauSach
                            && d.DangSuDung);

            if (!hopLe)
                return null;

            var cuonSach = new CuonSach
            {
                MaDauSach = maDauSach,
                TrangThai = "CON"
            };

            _context.CuonSach.Add(cuonSach);
            await _context.SaveChangesAsync();

            return cuonSach;
        }

        // 4. Sửa trạng thái cuốn sách
        // 0 = Không tìm thấy
        // 1 = Thành công
        // 2 = Cuốn sách đang được mượn
        // 3 = Trạng thái không hợp lệ
        public async Task<int> SuaAsync(int id, string trangThai)
        {
            await using var giaoDich = await _context.Database.BeginTransactionAsync();
            var cuonSach = await _context.KhoaCuonSachAsync(id);

            if (cuonSach == null)
                return 0;

            trangThai = (trangThai ?? "").Trim().ToUpperInvariant();

            // DANG_MUON chỉ được cập nhật khi lập phiếu mượn
            if (trangThai != "CON" &&
                trangThai != "HONG" &&
                trangThai != "MAT")
                return 3;

            // Không cho sửa sách đang được mượn
            bool dangMuon = await _context.ChiTietMuon
                .AnyAsync(ct => ct.MaCuonSach == id
                             && ct.NgayTraThucTe == null);

            if (cuonSach.TrangThai == "DANG_MUON" || dangMuon)
                return 2;

            cuonSach.TrangThai = trangThai;

            await _context.SaveChangesAsync();
            await giaoDich.CommitAsync();
            return 1;
        }

        // 5. Xóa cuốn sách
        // 0 = Không tìm thấy
        // 1 = Thành công
        // 2 = Cuốn sách đã có lịch sử mượn
        public async Task<int> XoaAsync(int id)
        {
            await using var giaoDich = await _context.Database.BeginTransactionAsync();
            var cuonSach = await _context.KhoaCuonSachAsync(id);

            if (cuonSach == null)
                return 0;

            // Giữ lại lịch sử mượn/trả
            bool daTungMuon = await _context.ChiTietMuon
                .AnyAsync(ct => ct.MaCuonSach == id);

            if (daTungMuon || cuonSach.TrangThai == "DANG_MUON")
                return 2;

            _context.CuonSach.Remove(cuonSach);
            await _context.SaveChangesAsync();
            await giaoDich.CommitAsync();

            return 1;
        }
    }
}
