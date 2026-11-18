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
            DateTime homNay = NgayThuVien.HomNay();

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

            int soCuonCon = await (
                from c in _context.CuonSach
                join d in _context.DauSach on c.MaDauSach equals d.MaDauSach
                where c.TrangThai == "CON" && d.DangSuDung
                select c
            ).CountAsync();

            return new ThongKeTongQuanResponse
            {
                TongTheLoai = await _context.TheLoai.CountAsync(),
                TongTacGia = await _context.TacGia.CountAsync(),
                TongDauSach = await _context.DauSach.CountAsync(),
                TongCuonSach = await _context.CuonSach.CountAsync(),
                TongDocGia = await _context.DocGia.CountAsync(),
                TongPhieuMuon = await _context.PhieuMuon.CountAsync(),

                SoCuonCon = soCuonCon,

                SoCuonDangMuon = await _context.ChiTietMuon
                    .CountAsync(ct => ct.NgayTraThucTe == null),

                SoCuonQuaHan = soCuonQuaHan,
                TongTienPhat = tongTienPhat
            };
        }

        // 2. Lấy danh sách các cuốn đang quá hạn
        public async Task<List<SachQuaHanResponse>> LayQuaHanAsync()
        {
            DateTime homNay = NgayThuVien.HomNay();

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
                SoNgayQuaHan = NgayThuVien.TinhSoNgayTre(s.HanTra, homNay)
            }).ToList();
        }

        // Mỗi dòng chi tiết mượn được tính là một lượt mượn của đầu sách.
        public Task<List<SachMuonNhieuResponse>> LaySachMuonNhieuAsync()
        {
            var truyVan =
                from ct in _context.ChiTietMuon
                join c in _context.CuonSach on ct.MaCuonSach equals c.MaCuonSach
                join d in _context.DauSach on c.MaDauSach equals d.MaDauSach
                group ct by new { d.MaDauSach, d.TenDauSach } into nhom
                orderby nhom.Count() descending, nhom.Key.MaDauSach
                select new SachMuonNhieuResponse
                {
                    MaDauSach = nhom.Key.MaDauSach,
                    TenDauSach = nhom.Key.TenDauSach,
                    SoLuotMuon = nhom.Count()
                };

            return truyVan.Take(5).ToListAsync();
        }

        public async Task<ThongKeTheoThangResponse> LayTheoThangAsync(int thang, int nam)
        {
            var dauThang = new DateTime(nam, thang, 1);
            var cuoiThang = new DateTime(nam, thang, DateTime.DaysInMonth(nam, thang));

            var phieuTrongThang = _context.PhieuMuon.Where(p =>
                p.NgayMuon >= dauThang && p.NgayMuon <= cuoiThang);

            int soCuonMuon = await (
                from ct in _context.ChiTietMuon
                join p in phieuTrongThang on ct.MaPhieuMuon equals p.MaPhieuMuon
                select ct
            ).CountAsync();

            // Tính số cuốn trả và tiền phạt theo ngày trả thực tế.
            var cuonTraTrongThang = _context.ChiTietMuon.Where(ct =>
                ct.NgayTraThucTe.HasValue
                && ct.NgayTraThucTe.Value >= dauThang
                && ct.NgayTraThucTe.Value <= cuoiThang);

            return new ThongKeTheoThangResponse
            {
                Thang = thang,
                Nam = nam,
                SoPhieuMuon = await phieuTrongThang.CountAsync(),
                SoCuonMuon = soCuonMuon,
                SoCuonTra = await cuonTraTrongThang.CountAsync(),
                TongTienPhat = await cuonTraTrongThang.SumAsync(ct => (decimal?)ct.TienPhat) ?? 0m
            };
        }
    }
}
