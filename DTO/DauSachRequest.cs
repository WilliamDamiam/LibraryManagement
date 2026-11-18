namespace LibraryManagement.DTOs
{
    public class DauSachRequest
    {
        public string TenDauSach { get; set; } = string.Empty;
        public int MaTheLoai { get; set; }
        public ushort? NamXuatBan { get; set; }
        public string? ISBN { get; set; }
        public bool DangSuDung { get; set; } = true;

        // Một đầu sách có thể có nhiều tác giả
        public List<int> MaTacGia { get; set; } = new();
    }

    // Thông tin tác giả để trả về API
    public class TacGiaDauSachResponse
    {
        public int MaTacGia { get; set; }
        public string TenTacGia { get; set; } = string.Empty;
    }

    // Thông tin đầu sách trả về API
    public class DauSachResponse
    {
        public int MaDauSach { get; set; }
        public string TenDauSach { get; set; } = string.Empty;
        public int MaTheLoai { get; set; }
        public string TenTheLoai { get; set; } = string.Empty;
        public ushort? NamXuatBan { get; set; }
        public string? ISBN { get; set; }
        public bool DangSuDung { get; set; }

        public List<TacGiaDauSachResponse> DanhSachTacGia
        { get; set; } = new();
    }
}
