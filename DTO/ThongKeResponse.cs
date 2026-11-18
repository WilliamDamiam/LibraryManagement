namespace LibraryManagement.DTOs
{
    // Dữ liệu thống kê tổng quan thư viện
    public class ThongKeTongQuanResponse
    {
        public int TongTheLoai { get; set; }
        public int TongTacGia { get; set; }
        public int TongDauSach { get; set; }
        public int TongCuonSach { get; set; }
        public int TongDocGia { get; set; }
        public int TongPhieuMuon { get; set; }

        public int SoCuonCon { get; set; }
        public int SoCuonDangMuon { get; set; }
        public int SoCuonQuaHan { get; set; }

        public decimal TongTienPhat { get; set; }
    }

    // Thông tin một cuốn sách đang quá hạn
    public class SachQuaHanResponse
    {
        public int MaPhieuMuon { get; set; }
        public int MaDocGia { get; set; }
        public string HoTenDocGia { get; set; } = string.Empty;

        public int MaCuonSach { get; set; }
        public string TenDauSach { get; set; } = string.Empty;

        public DateTime HanTra { get; set; }
        public int SoNgayQuaHan { get; set; }
    }

    public class SachMuonNhieuResponse
    {
        public int MaDauSach { get; set; }
        public string TenDauSach { get; set; } = string.Empty;
        public int SoLuotMuon { get; set; }
    }

    public class ThongKeTheoThangResponse
    {
        public int Thang { get; set; }
        public int Nam { get; set; }
        public int SoPhieuMuon { get; set; }
        public int SoCuonMuon { get; set; }
        public int SoCuonTra { get; set; }
        public decimal TongTienPhat { get; set; }
    }
}
