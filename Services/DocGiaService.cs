using LibraryManagement.Data;
using LibraryManagement.DTOs;
using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Services
{
    public class DocGiaService
    {
        private readonly LibraryDbContext _context;

        public DocGiaService(LibraryDbContext context)
        {
            _context = context;
        }

        // Chuyển chuỗi rỗng thành null, xóa khoảng trắng thừa
        private static string? ChuanHoa(string? giaTri)
        {
            return string.IsNullOrWhiteSpace(giaTri)
                ? null : giaTri.Trim();
        }

        // 1. Lấy toàn bộ danh sách độc giả
        public async Task<List<DocGia>> LayDanhSachAsync()
        {
            return await _context.DocGia
                .AsNoTracking()
                .OrderBy(d => d.MaDocGia)
                .ToListAsync();
        }

        // 2. Lấy độc giả theo mã
        public async Task<DocGia?> LayTheoMaAsync(int id)
        {
            return await _context.DocGia
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.MaDocGia == id);
        }

        // 3. Kiểm tra dữ liệu trước khi thêm hoặc sửa
        public async Task<string?> KiemTraAsync(
            DocGiaRequest request, int? id = null)
        {
            if (string.IsNullOrWhiteSpace(request.HoTen))
                return "Họ tên không được để trống!";

            if (request.HoTen.Trim().Length > 100)
                return "Họ tên tối đa 100 ký tự!";

            string? soDienThoai = ChuanHoa(request.SoDienThoai);
            string? diaChi = ChuanHoa(request.DiaChi);
            string? email = ChuanHoa(request.Email);

            if (soDienThoai != null && soDienThoai.Length > 15)
                return "Số điện thoại tối đa 15 ký tự!";

            if (diaChi != null && diaChi.Length > 200)
                return "Địa chỉ tối đa 200 ký tự!";

            if (email != null)
            {
                if (email.Length > 150)
                    return "Email tối đa 150 ký tự!";

                // Kiểm tra email có bị trùng với độc giả khác không
                bool trungEmail = await _context.DocGia
                    .AnyAsync(d => d.Email == email &&
                                   d.MaDocGia != (id ?? 0));

                if (trungEmail)
                    return "Email đã tồn tại!";
            }

            return null;
        }

        // 4. Thêm độc giả mới
        public async Task<DocGia> ThemAsync(DocGiaRequest request)
        {
            var docGia = new DocGia
            {
                HoTen = request.HoTen.Trim(),
                SoDienThoai = ChuanHoa(request.SoDienThoai),
                DiaChi = ChuanHoa(request.DiaChi),
                Email = ChuanHoa(request.Email),
                DangHoatDong = request.DangHoatDong
            };

            _context.DocGia.Add(docGia);
            await _context.SaveChangesAsync();

            return docGia;
        }

        // 5. Cập nhật thông tin độc giả
        // 0 = Không tìm thấy
        // 1 = Thành công
        // 2 = Đang mượn sách, không thể ngừng hoạt động
        public async Task<int> SuaAsync(
            int id, DocGiaRequest request)
        {
            await using var giaoDich = await _context.Database.BeginTransactionAsync();
            var docGia = await _context.KhoaDocGiaAsync(id);

            if (docGia == null)
                return 0;

            // Không cho vô hiệu hóa độc giả còn sách chưa trả
            if (!request.DangHoatDong)
            {
                bool dangMuon = await (
                    from p in _context.PhieuMuon
                    join ct in _context.ChiTietMuon
                        on p.MaPhieuMuon equals ct.MaPhieuMuon
                    where p.MaDocGia == id
                       && ct.NgayTraThucTe == null
                    select ct
                ).AnyAsync();

                if (dangMuon)
                    return 2;
            }

            docGia.HoTen = request.HoTen.Trim();
            docGia.SoDienThoai = ChuanHoa(request.SoDienThoai);
            docGia.DiaChi = ChuanHoa(request.DiaChi);
            docGia.Email = ChuanHoa(request.Email);
            docGia.DangHoatDong = request.DangHoatDong;

            await _context.SaveChangesAsync();
            await giaoDich.CommitAsync();

            return 1;
        }

        // 6. Xóa độc giả
        // 0 = Không tìm thấy
        // 1 = Xóa thành công
        // 2 = Đã có lịch sử mượn sách
        public async Task<int> XoaAsync(int id)
        {
            await using var giaoDich = await _context.Database.BeginTransactionAsync();
            var docGia = await _context.KhoaDocGiaAsync(id);

            if (docGia == null)
                return 0;

            // Không xóa độc giả đã từng lập phiếu mượn
            bool daTungMuon = await _context.PhieuMuon
                .AnyAsync(p => p.MaDocGia == id);

            if (daTungMuon)
                return 2;

            _context.DocGia.Remove(docGia);
            await _context.SaveChangesAsync();
            await giaoDich.CommitAsync();

            return 1;
        }
    }
}
