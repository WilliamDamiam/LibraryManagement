namespace LibraryManagement.DTOs
{
    // Dữ liệu nhận khi lập phiếu mượn
    public class TaoPhieuMuonRequest
    {
        public int MaDocGia { get; set; }

        // Danh sách mã cuốn sách muốn mượn
        public List<int> MaCuonSach { get; set; } = new();
    }

    // Thông tin từng cuốn trong phiếu mượn
    public class CuonSachMuonResponse
    {
        public int MaCuonSach { get; set; }
        public string TenDauSach { get; set; } = string.Empty;
        public string TrangThai { get; set; } = string.Empty;
        public DateTime? NgayTraThucTe { get; set; }
        public int SoNgayTre { get; set; }
        public decimal TienPhat { get; set; }
    }

    // Thông tin phiếu mượn trả về API
    public class PhieuMuonResponse
    {
        public int MaPhieuMuon { get; set; }
        public int MaDocGia { get; set; }
        public string HoTenDocGia { get; set; } = string.Empty;
        public DateTime NgayMuon { get; set; }
        public DateTime HanTra { get; set; }

        public List<CuonSachMuonResponse> DanhSachCuonSach
        { get; set; } = new();
    }

    // Dữ liệu nhận khi trả một cuốn sách
    public class TraSachRequest
    {
        public int MaCuonSach { get; set; }
    }

}
