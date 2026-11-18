
using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Services
{
    // Tầng xử lý nghiệp vụ thể loại sách
    public class TheLoaiService
    {
        private readonly LibraryDbContext _context;

        // Nhận DbContext thông qua Dependency Injection
        public TheLoaiService(LibraryDbContext context)
        {
            _context = context;
        }

        // Lấy toàn bộ thể loại từ MySQL
        public async Task<List<TheLoai>> LayDanhSachAsync()
        {
            return await _context.TheLoai
                .AsNoTracking()
                .OrderBy(t => t.MaTheLoai)
                .ToListAsync();
        }

        // Lấy một thể loại theo mã ID
        public async Task<TheLoai?> LayTheoMaAsync(int maTheLoai)
        {
            return await _context.TheLoai
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.MaTheLoai == maTheLoai);
        }

        // Thêm thể loại sách mới
        public async Task<TheLoai?> ThemAsync(string tenTheLoai)
        {
            // Xóa khoảng trắng thừa
            tenTheLoai = tenTheLoai.Trim();

            // Kiểm tra tên thể loại đã tồn tại chưa
            bool daTonTai = await _context.TheLoai
                .AnyAsync(t => t.TenTheLoai == tenTheLoai);

            if (daTonTai)
                return null;

            // Tạo thể loại mới
            var theLoai = new TheLoai
            {
                TenTheLoai = tenTheLoai
            };

            // Lưu xuống MySQL
            _context.TheLoai.Add(theLoai);
            await _context.SaveChangesAsync();

            return theLoai;
        }

        // Sửa tên thể loại theo mã ID
        // Trả về:
        // 0 = Không tìm thấy
        // 1 = Sửa thành công
        // 2 = Tên thể loại đã tồn tại
        public async Task<int> SuaAsync(int id, string tenMoi)
        {
            // Tìm thể loại cần sửa
            var theLoai = await _context.TheLoai
                .FirstOrDefaultAsync(t => t.MaTheLoai == id);

            if (theLoai == null)
                return 0;

            // Xóa khoảng trắng thừa
            tenMoi = tenMoi.Trim();

            // Kiểm tra tên mới có trùng thể loại khác không
            bool daTonTai = await _context.TheLoai
                .AnyAsync(t => t.TenTheLoai == tenMoi
                            && t.MaTheLoai != id);

            if (daTonTai)
                return 2;

            // Cập nhật tên thể loại
            theLoai.TenTheLoai = tenMoi;

            // Lưu thay đổi xuống MySQL
            await _context.SaveChangesAsync();

            return 1;
        }

        // Xóa thể loại theo mã
        // 0 = Không tìm thấy
        // 1 = Xóa thành công
        // 2 = Thể loại đang có đầu sách sử dụng
        public async Task<int> XoaAsync(int id)
        {
            // Tìm thể loại cần xóa
            var theLoai = await _context.TheLoai
                .FirstOrDefaultAsync(t => t.MaTheLoai == id);

            if (theLoai == null)
                return 0;

            // Kiểm tra thể loại có đầu sách liên kết không
            bool dangSuDung = await _context.DauSach
                .AnyAsync(d => d.MaTheLoai == id);

            if (dangSuDung)
                return 2;

            // Xóa thể loại
            _context.TheLoai.Remove(theLoai);
            await _context.SaveChangesAsync();

            return 1;
        }




    }
}
