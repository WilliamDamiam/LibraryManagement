using LibraryManagement.Data;
using LibraryManagement.DTOs;
using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Services
{
    public class PhieuMuonService
    {
        private readonly LibraryDbContext _context;

        public PhieuMuonService(LibraryDbContext context)
        {
            _context = context;
        }

        // 1. Lấy tất cả phiếu mượn
        public async Task<List<PhieuMuonResponse>> LayDanhSachAsync()
        {
            return await LayDuLieuAsync(null);
        }

        // 2. Lấy phiếu mượn theo mã
        public async Task<PhieuMuonResponse?> LayTheoMaAsync(int id)
        {
            var danhSach = await LayDuLieuAsync(id);
            return danhSach.FirstOrDefault();
        }

        // Hàm đọc dữ liệu phiếu mượn và các cuốn sách
        private async Task<List<PhieuMuonResponse>> LayDuLieuAsync(int? id)
        {
            var danhSachPhieu = await (
                from p in _context.PhieuMuon.AsNoTracking()
                join d in _context.DocGia.AsNoTracking()
                    on p.MaDocGia equals d.MaDocGia
                where !id.HasValue || p.MaPhieuMuon == id.Value
                orderby p.MaPhieuMuon descending
                select new
                {
                    p.MaPhieuMuon,
                    p.MaDocGia,
                    d.HoTen,
                    p.NgayMuon,
                    p.HanTra
                }
            ).ToListAsync();

            if (danhSachPhieu.Count == 0)
                return new List<PhieuMuonResponse>();

            var maPhieu = danhSachPhieu
                .Select(p => p.MaPhieuMuon)
                .ToList();

            var chiTiet = await (
                from ct in _context.ChiTietMuon.AsNoTracking()
                join c in _context.CuonSach.AsNoTracking()
                    on ct.MaCuonSach equals c.MaCuonSach
                join d in _context.DauSach.AsNoTracking()
                    on c.MaDauSach equals d.MaDauSach
                where maPhieu.Contains(ct.MaPhieuMuon)
                select new
                {
                    ct.MaPhieuMuon,
                    ct.MaCuonSach,
                    d.TenDauSach,
                    c.TrangThai,
                    ct.NgayTraThucTe,
                    ct.TienPhat
                }
            ).ToListAsync();

            return danhSachPhieu.Select(p => new PhieuMuonResponse
            {
                MaPhieuMuon = p.MaPhieuMuon,
                MaDocGia = p.MaDocGia,
                HoTenDocGia = p.HoTen,
                NgayMuon = p.NgayMuon,
                HanTra = p.HanTra,

                DanhSachCuonSach = chiTiet
                    .Where(ct => ct.MaPhieuMuon == p.MaPhieuMuon)
                    .Select(ct => new CuonSachMuonResponse
                    {
                        MaCuonSach = ct.MaCuonSach,
                        TenDauSach = ct.TenDauSach,
                        TrangThai = ct.TrangThai,
                        NgayTraThucTe = ct.NgayTraThucTe,
                        TienPhat = ct.TienPhat
                    }).ToList()

            }).ToList();
        }

        // 3. Lập phiếu mượn sách
        // Kết quả gồm: Mã phiếu, HTTP Status, Thông báo lỗi
        public async Task<(int MaPhieu, int HttpCode, string ThongBao)>
            MuonSachAsync(TaoPhieuMuonRequest request)
        {
            // Kiểm tra dữ liệu đầu vào
            if (request.MaDocGia <= 0)
                return (0, 400, "Mã độc giả không hợp lệ!");

            if (request.MaCuonSach == null ||
                request.MaCuonSach.Count == 0)
                return (0, 400, "Phải chọn ít nhất một cuốn sách!");

            if (request.MaCuonSach.Count > 3)
                return (0, 400, "Mỗi lần chỉ được chọn tối đa 3 cuốn!");

            if (request.MaCuonSach.Any(ma => ma <= 0))
                return (0, 400, "Mã cuốn sách không hợp lệ!");

            // Không cho nhập trùng mã cuốn trong cùng một phiếu
            if (request.MaCuonSach.Distinct().Count()
                != request.MaCuonSach.Count)
                return (0, 400, "Danh sách có mã cuốn sách bị trùng!");

            // Bắt đầu giao dịch
            await using var giaoDich =
                await _context.Database.BeginTransactionAsync();

            // Khóa độc giả để tránh hai yêu cầu mượn cùng lúc
            var docGia = (await _context.DocGia
                .FromSqlInterpolated(
                    $"SELECT * FROM `DocGia` WHERE `MaDocGia` = {request.MaDocGia} FOR UPDATE")
                .ToListAsync()).FirstOrDefault();

            if (docGia == null)
                return (0, 404, "Không tìm thấy độc giả!");

            if (!docGia.DangHoatDong)
                return (0, 409, "Độc giả đã ngừng hoạt động!");

            // Đếm số cuốn độc giả đang mượn nhưng chưa trả
            int soCuonDangMuon = await (
                from p in _context.PhieuMuon
                join ct in _context.ChiTietMuon
                    on p.MaPhieuMuon equals ct.MaPhieuMuon
                where p.MaDocGia == request.MaDocGia
                   && ct.NgayTraThucTe == null
                select ct.MaCuonSach
            ).CountAsync();

            // Tổng số cuốn sau khi mượn không được quá 3
            if (soCuonDangMuon + request.MaCuonSach.Count > 3)
                return (0, 409,
                    "Độc giả chỉ được mượn tối đa 3 cuốn chưa trả!");

            var danhSachCuon = new List<CuonSach>();

            // Khóa các cuốn sách theo thứ tự mã
            foreach (int ma in request.MaCuonSach.OrderBy(x => x))
            {
                var cuon = (await _context.CuonSach
                    .FromSqlInterpolated(
                        $"SELECT * FROM `CuonSach` WHERE `MaCuonSach` = {ma} FOR UPDATE")
                    .ToListAsync()).FirstOrDefault();

                if (cuon == null)
                    return (0, 404, $"Không tìm thấy cuốn sách {ma}!");

                if (cuon.TrangThai != "CON")
                    return (0, 409,
                        $"Cuốn sách {ma} hiện không thể mượn!");

                // Kiểm tra đầu sách còn đang được sử dụng
                bool dauSachHopLe = await _context.DauSach
                    .AnyAsync(d => d.MaDauSach == cuon.MaDauSach
                                && d.DangSuDung);

                if (!dauSachHopLe)
                    return (0, 409,
                        $"Đầu sách của cuốn {ma} đã ngừng sử dụng!");

                // Phòng trường hợp trạng thái sách và lịch sử bị lệch
                bool dangCoPhieuMuon = await _context.ChiTietMuon
                    .AnyAsync(ct => ct.MaCuonSach == ma
                                 && ct.NgayTraThucTe == null);

                if (dangCoPhieuMuon)
                    return (0, 409,
                        $"Cuốn sách {ma} đang có phiếu mượn chưa trả!");

                danhSachCuon.Add(cuon);
            }

            // Lấy ngày hiện tại, không lấy giờ
            DateTime homNay = DateTime.Today;

            var phieuMuon = new PhieuMuon
            {
                MaDocGia = request.MaDocGia,
                NgayMuon = homNay,
                HanTra = homNay.AddDays(14)
            };

            _context.PhieuMuon.Add(phieuMuon);
            await _context.SaveChangesAsync();

            // Thêm chi tiết phiếu và đổi trạng thái các cuốn
            foreach (var cuon in danhSachCuon)
            {
                _context.ChiTietMuon.Add(new ChiTietMuon
                {
                    MaPhieuMuon = phieuMuon.MaPhieuMuon,
                    MaCuonSach = cuon.MaCuonSach,
                    NgayTraThucTe = null,
                    TienPhat = 0m
                });

                cuon.TrangThai = "DANG_MUON";
            }

            await _context.SaveChangesAsync();

            // Chỉ xác nhận khi toàn bộ dữ liệu đã lưu thành công
            await giaoDich.CommitAsync();

            return (phieuMuon.MaPhieuMuon, 201, "");
        }

        // 4. Trả một cuốn sách trong phiếu mượn
        public async Task<(int HttpCode, string ThongBao,
            DateTime? NgayTra, int SoNgayTre, decimal TienPhat)>
            TraSachAsync(int maPhieuMuon, int maCuonSach)
        {
            // Kiểm tra mã đầu vào
            if (maPhieuMuon <= 0 || maCuonSach <= 0)
                return (400, "Mã phiếu hoặc mã cuốn không hợp lệ!",
                    null, 0, 0);

            // Giao dịch đảm bảo cập nhật cùng lúc hai bảng
            await using var giaoDich =
                await _context.Database.BeginTransactionAsync();

            // Tìm phiếu mượn
            var phieu = await _context.PhieuMuon
                .AsNoTracking()
                .FirstOrDefaultAsync(p =>
                    p.MaPhieuMuon == maPhieuMuon);

            if (phieu == null)
                return (404, "Không tìm thấy phiếu mượn!",
                    null, 0, 0);

            // Khóa cuốn sách để tránh cập nhật đồng thời
            var cuon = (await _context.CuonSach
                .FromSqlInterpolated(
                    $"SELECT * FROM `CuonSach` WHERE `MaCuonSach` = {maCuonSach} FOR UPDATE")
                .ToListAsync()).FirstOrDefault();

            if (cuon == null)
                return (404, "Không tìm thấy cuốn sách!",
                    null, 0, 0);

            // Tìm chi tiết mượn của đúng phiếu và đúng cuốn
            var chiTiet = await _context.ChiTietMuon
                .FirstOrDefaultAsync(ct =>
                    ct.MaPhieuMuon == maPhieuMuon &&
                    ct.MaCuonSach == maCuonSach);

            if (chiTiet == null)
                return (404, "Cuốn sách không thuộc phiếu mượn này!",
                    null, 0, 0);

            // Không cho trả lại một lượt mượn đã hoàn tất
            if (chiTiet.NgayTraThucTe != null)
                return (409, "Cuốn sách này đã được trả trước đó!",
                    null, 0, 0);

            if (cuon.TrangThai != "DANG_MUON")
                return (409, "Trạng thái cuốn sách không hợp lệ!",
                    null, 0, 0);

            // Lấy ngày trả thực tế
            DateTime homNay = DateTime.Today;

            // Số ngày trễ = ngày trả - hạn trả
            // Nếu trả sớm hoặc đúng hạn thì bằng 0
            int soNgayTre = Math.Max(
                0, (homNay - phieu.HanTra.Date).Days);

            // Mỗi ngày quá hạn phạt 5.000 đồng / cuốn
            decimal tienPhat = soNgayTre * 5000m;

            // Lưu ngày trả và tiền phạt
            chiTiet.NgayTraThucTe = homNay;
            chiTiet.TienPhat = tienPhat;

            // Đưa cuốn sách về trạng thái còn
            cuon.TrangThai = "CON";

            await _context.SaveChangesAsync();
            await giaoDich.CommitAsync();

            return (200, "Trả sách thành công!",
                homNay, soNgayTre, tienPhat);
        }




    }
}
