namespace LibraryManagement.DTOs
{
    // Dữ liệu để thêm cuốn sách
    public class TaoCuonSachRequest
    {
        public int MaDauSach { get; set; }
    }

    // Dữ liệu để sửa trạng thái cuốn sách
    public class SuaCuonSachRequest
    {
        public string TrangThai { get; set; } = string.Empty;
    }

    // Dữ liệu trả về cho Postman và giao diện
    public class CuonSachResponse
    {
        public int MaCuonSach { get; set; }
        public int MaDauSach { get; set; }
        public string TenDauSach { get; set; } = string.Empty;
        public string TrangThai { get; set; } = string.Empty;
    }
}
