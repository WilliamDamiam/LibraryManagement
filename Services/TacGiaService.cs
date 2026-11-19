using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace LibraryManagement.Services
{
    // Tầng xử lý nghiệp vụ quản lý tác giả
    public class TacGiaService
    {
        private const int LoiBanGhiDangDuocThamChieu = 1451;
        private readonly LibraryDbContext _context;

        // Nhận DbContext từ ASP.NET Core
        public TacGiaService(LibraryDbContext context)
        {
            _context = context;
        }

        // 1. Lấy danh sách tất cả tác giả
        public async Task<List<TacGia>> LayDanhSachAsync()
        {
            return await _context.TacGia
                .AsNoTracking()
                .OrderBy(t => t.MaTacGia)
                .ToListAsync();
        }

        // 2. Lấy tác giả theo mã
        public async Task<TacGia?> LayTheoMaAsync(int id)
        {
            return await _context.TacGia
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.MaTacGia == id);
        }

        // 3. Thêm tác giả mới
        public async Task<TacGia> ThemAsync(string tenTacGia)
        {
            var tacGia = new TacGia
            {
                TenTacGia = tenTacGia.Trim()
            };

            _context.TacGia.Add(tacGia);
            await _context.SaveChangesAsync();

            return tacGia;
        }

        // 4. Sửa thông tin tác giả
        public async Task<bool> SuaAsync(int id, string tenMoi)
        {
            var tacGia = await _context.TacGia
                .FirstOrDefaultAsync(t => t.MaTacGia == id);

            if (tacGia == null)
                return false;

            tacGia.TenTacGia = tenMoi.Trim();
            await _context.SaveChangesAsync();

            return true;
        }

        // 5. Xóa tác giả
        // 0 = Không tồn tại
        // 1 = Xóa thành công
        // 2 = Đang liên kết với đầu sách
        public async Task<int> XoaAsync(int id)
        {
            var tacGia = await _context.TacGia
                .FirstOrDefaultAsync(t => t.MaTacGia == id);

            if (tacGia == null)
                return 0;

            // Kiểm tra tác giả đã được gán cho sách chưa
            bool dangSuDung = await _context.DauSachTacGia
                .AnyAsync(t => t.MaTacGia == id);

            if (dangSuDung)
                return 2;

            _context.TacGia.Remove(tacGia);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Tác giả đã bị xóa bởi một yêu cầu khác.
                _context.Entry(tacGia).State = EntityState.Detached;
                return 0;
            }
            catch (DbUpdateException ex) when (
                ex.InnerException is MySqlException { Number: LoiBanGhiDangDuocThamChieu })
            {
                // Tác giả vừa được gán cho đầu sách sau bước kiểm tra.
                _context.Entry(tacGia).State = EntityState.Detached;
                return 2;
            }

            return 1;
        }
    }
}
