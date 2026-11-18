using LibraryManagement.Data;
using LibraryManagement.DTOs;
using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Services
{
    public class DauSachService
    {
        private readonly LibraryDbContext _context;

        public DauSachService(LibraryDbContext context)
        {
            _context = context;
        }

        // 1. Lấy danh sách đầu sách kèm thể loại và tác giả
        public async Task<List<DauSachResponse>> LayDanhSachAsync()
        {
            return await LayDuLieuAsync(null);
        }

        // 2. Lấy đầu sách theo mã
        public async Task<DauSachResponse?> LayTheoMaAsync(int id)
        {
            var danhSach = await LayDuLieuAsync(id);
            return danhSach.FirstOrDefault();
        }

        // Hàm chung để lấy dữ liệu từ các bảng
        private async Task<List<DauSachResponse>> LayDuLieuAsync(int? id)
        {
            var truyVan = _context.DauSach.AsNoTracking();

            if (id.HasValue)
                truyVan = truyVan.Where(s => s.MaDauSach == id.Value);

            var dauSach = await truyVan
                .OrderBy(s => s.MaDauSach)
                .ToListAsync();

            if (dauSach.Count == 0)
                return new List<DauSachResponse>();

            var theLoai = await _context.TheLoai
                .AsNoTracking().ToListAsync();

            var lienKet = await _context.DauSachTacGia
                .AsNoTracking().ToListAsync();

            var tacGia = await _context.TacGia
                .AsNoTracking().ToListAsync();

            var ketQua = dauSach.Select(s => new DauSachResponse
            {
                MaDauSach = s.MaDauSach,
                TenDauSach = s.TenDauSach,
                MaTheLoai = s.MaTheLoai,
                TenTheLoai = theLoai
                    .FirstOrDefault(t => t.MaTheLoai == s.MaTheLoai)?
                    .TenTheLoai ?? "",
                NamXuatBan = s.NamXuatBan,
                ISBN = s.ISBN,
                DangSuDung = s.DangSuDung,

                DanhSachTacGia =
                    (from lk in lienKet
                     join tg in tacGia on lk.MaTacGia equals tg.MaTacGia
                     where lk.MaDauSach == s.MaDauSach
                     select new TacGiaDauSachResponse
                     {
                         MaTacGia = tg.MaTacGia,
                         TenTacGia = tg.TenTacGia
                     }).ToList()

            }).ToList();

            return ketQua;
        }

        // 3. Kiểm tra dữ liệu trước khi thêm hoặc sửa
        public async Task<string?> KiemTraAsync(
            DauSachRequest request, int? id = null)
        {
            if (string.IsNullOrWhiteSpace(request.TenDauSach))
                return "Tên đầu sách không được để trống!";

            if (request.TenDauSach.Trim().Length > 200)
                return "Tên đầu sách tối đa 200 ký tự!";

            bool coTheLoai = await _context.TheLoai
                .AnyAsync(t => t.MaTheLoai == request.MaTheLoai);

            if (!coTheLoai)
                return "Mã thể loại không tồn tại!";

            int namToiDa = Math.Min(2100, NgayThuVien.HomNay().Year);
            if (request.NamXuatBan is ushort nam && (nam < 1400 || nam > namToiDa))
                return $"Năm xuất bản phải từ 1400 đến {namToiDa}!";

            string? isbn = request.ISBN?.Trim();

            if (!string.IsNullOrEmpty(isbn))
            {
                if (isbn.Length > 20)
                    return "ISBN tối đa 20 ký tự!";

                bool trungISBN = await _context.DauSach
                    .AnyAsync(s => s.ISBN == isbn &&
                                   s.MaDauSach != (id ?? 0));

                if (trungISBN)
                    return "ISBN đã tồn tại!";
            }

            if (request.MaTacGia == null ||
                request.MaTacGia.Count == 0)
                return "Vui lòng chọn ít nhất một tác giả!";

            var danhSachMa = request.MaTacGia.Distinct().ToList();

            if (danhSachMa.Any(ma => ma <= 0))
                return "Mã tác giả không hợp lệ!";

            int soTacGia = await _context.TacGia
                .CountAsync(t => danhSachMa.Contains(t.MaTacGia));

            if (soTacGia != danhSachMa.Count)
                return "Có mã tác giả không tồn tại!";

            return null;
        }

        // 4. Thêm đầu sách mới
        public async Task<DauSach> ThemAsync(DauSachRequest request)
        {
            // Transaction giúp thêm sách và tác giả cùng thành công
            await using var giaoDich =
                await _context.Database.BeginTransactionAsync();

            var sach = new DauSach
            {
                TenDauSach = request.TenDauSach.Trim(),
                MaTheLoai = request.MaTheLoai,
                NamXuatBan = request.NamXuatBan,
                ISBN = string.IsNullOrWhiteSpace(request.ISBN)
                    ? null : request.ISBN.Trim(),
                DangSuDung = request.DangSuDung
            };

            _context.DauSach.Add(sach);
            await _context.SaveChangesAsync();

            // Lúc này MySQL đã cấp MaDauSach cho sách
            foreach (int maTacGia in request.MaTacGia.Distinct())
            {
                _context.DauSachTacGia.Add(new DauSachTacGia
                {
                    MaDauSach = sach.MaDauSach,
                    MaTacGia = maTacGia
                });
            }

            await _context.SaveChangesAsync();
            await giaoDich.CommitAsync();

            return sach;
        }

        // 5. Sửa đầu sách
        public async Task<bool> SuaAsync(
            int id, DauSachRequest request)
        {
            var sach = await _context.DauSach
                .FirstOrDefaultAsync(s => s.MaDauSach == id);

            if (sach == null)
                return false;

            sach.TenDauSach = request.TenDauSach.Trim();
            sach.MaTheLoai = request.MaTheLoai;
            sach.NamXuatBan = request.NamXuatBan;
            sach.ISBN = string.IsNullOrWhiteSpace(request.ISBN)
                ? null : request.ISBN.Trim();
            sach.DangSuDung = request.DangSuDung;

            // Xóa liên kết tác giả cũ
            var lienKetCu = await _context.DauSachTacGia
                .Where(x => x.MaDauSach == id)
                .ToListAsync();

            _context.DauSachTacGia.RemoveRange(lienKetCu);

            // Gán lại danh sách tác giả mới
            foreach (int maTacGia in request.MaTacGia.Distinct())
            {
                _context.DauSachTacGia.Add(new DauSachTacGia
                {
                    MaDauSach = id,
                    MaTacGia = maTacGia
                });
            }

            await _context.SaveChangesAsync();
            return true;
        }

        // 6. Xóa đầu sách
        // 0 = Không tìm thấy
        // 1 = Thành công
        // 2 = Đã có cuốn sách thuộc đầu sách
        public async Task<int> XoaAsync(int id)
        {
            var sach = await _context.DauSach
                .FirstOrDefaultAsync(s => s.MaDauSach == id);

            if (sach == null)
                return 0;

            bool coCuonSach = await _context.CuonSach
                .AnyAsync(c => c.MaDauSach == id);

            if (coCuonSach)
                return 2;

            // Xóa liên kết tác giả trước
            var lienKet = await _context.DauSachTacGia
                .Where(x => x.MaDauSach == id)
                .ToListAsync();

            _context.DauSachTacGia.RemoveRange(lienKet);
            _context.DauSach.Remove(sach);

            await _context.SaveChangesAsync();
            return 1;
        }
    }
}
