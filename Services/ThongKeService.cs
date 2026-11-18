using LibraryManagement.Data;
using LibraryManagement.DTOs;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Services
{
    public class ThongKeService
    {
        private readonly LibraryDbContext _context;

        public ThongKeService(LibraryDbContext context)
        {
            _context = context;
        }

        // 1. Thống kê tổng quan thư viện
        public async Task<ThongKeTongQuanResponse> LayTongQuanAsync()
        {
            DateTime homNay = DateTime.Today;

            // Đếm số cuốn chưa trả và đã quá hạn
            int soCuonQuaHan = await (
                from ct in _context.ChiTietMuon
                join p in _context.PhieuMuon
                    on ct.MaPhieuMuon equals p.MaPhieuMuon
                where ct.NgayTraThucTe == null
                   && p.HanTra < homNay
                select ct
            ).CountAsync();

            // Tổng tiền phạt đã ghi nhận khi trả sách
            decimal tongTienPhat = await _context.ChiTietMuon
                .SumAsync(ct => (decimal?)ct.TienPhat) ?? 0m;

            return new ThongKeTongQuanResponse
            {
                TongTheLoai = await _context.TheLoai.CountAsync(),
                TongTacGia = await _context.TacGia.CountAsync(),
                TongDauSach = await _context.DauSach.CountAsync(),
                TongCuonSach = await _context.CuonSach.CountAsync(),
                TongDocGia = await _context.DocGia.CountAsync(),
                TongPhieuMuon = await _context.PhieuMuon.CountAsync(),

                SoCuonCon = await _context.CuonSach
                    .CountAsync(c => c.TrangThai == "CON"),

                SoCuonDangMuon = await _context.ChiTietMuon
                    .CountAsync(ct => ct.NgayTraThucTe == null),

                SoCuonQuaHan = soCuonQuaHan,
                TongTienPhat = tongTienPhat
            };
        }

        // 2. Lấy danh sách các cuốn đang quá hạn
        public async Task<List<SachQuaHanResponse>> LayQuaHanAsync()
        {
            DateTime homNay = DateTime.Today;

            var danhSach = await (
                from ct in _context.ChiTietMuon.AsNoTracking()
                join p in _context.PhieuMuon.AsNoTracking()
                    on ct.MaPhieuMuon equals p.MaPhieuMuon
                join dg in _context.DocGia.AsNoTracking()
                    on p.MaDocGia equals dg.MaDocGia
                join c in _context.CuonSach.AsNoTracking()
                    on ct.MaCuonSach equals c.MaCuonSach
                join d in _context.DauSach.AsNoTracking()
                    on c.MaDauSach equals d.MaDauSach
                where ct.NgayTraThucTe == null
                   && p.HanTra < homNay
                orderby p.HanTra
                select new
                {
                    p.MaPhieuMuon,
                    p.MaDocGia,
                    dg.HoTen,
                    ct.MaCuonSach,
                    d.TenDauSach,
                    p.HanTra
                }
            ).ToListAsync();

            return danhSach.Select(s => new SachQuaHanResponse
            {
                MaPhieuMuon = s.MaPhieuMuon,
                MaDocGia = s.MaDocGia,
                HoTenDocGia = s.HoTen,
                MaCuonSach = s.MaCuonSach,
                TenDauSach = s.TenDauSach,
                HanTra = s.HanTra,
                SoNgayQuaHan = (homNay - s.HanTra.Date).Days
            }).ToList();
        }
    }
}
