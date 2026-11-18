using LibraryManagement.Models;
using LibraryManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers.api
{
    // API quản lý thể loại sách
    [ApiController]
    [Route("api/theloai")]
    [Tags("Quản lý thể loại")]
    public class TheLoaiApiController : ControllerBase
    {
        private readonly TheLoaiService _service;

        // Nhận Service từ ASP.NET Core
        public TheLoaiApiController(TheLoaiService service)
        {
            _service = service;
        }

        // GET: api/theloai
        // Lấy danh sách tất cả thể loại
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var danhSach = await _service.LayDanhSachAsync();
            return Ok(danhSach);
        }

        // GET: api/theloai/1
        // Lấy thông tin thể loại theo mã
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var theLoai = await _service.LayTheoMaAsync(id);

            // Không tìm thấy thể loại
            if (theLoai == null)
            {
                return NotFound("Không tìm thấy thể loại!");
            }

            // Trả về thể loại tìm được
            return Ok(theLoai);
        }

        // POST: api/theloai
        // Thêm thể loại mới
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TheLoai request)
        {
            // Kiểm tra tên thể loại
            if (string.IsNullOrWhiteSpace(request.TenTheLoai))
                return BadRequest("Tên thể loại không được để trống!");

            // Gọi tầng Service
            var theLoai = await _service.ThemAsync(request.TenTheLoai);

            // Tên thể loại đã tồn tại
            if (theLoai == null)
                return Conflict("Tên thể loại đã tồn tại!");

            // Thêm thành công
            return CreatedAtAction(
                nameof(GetById),
                new { id = theLoai.MaTheLoai },
                theLoai
            );
        }

        // PUT: api/theloai/9
        // Cập nhật tên thể loại
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id, [FromBody] TheLoai request)
        {
            // Kiểm tra tên thể loại
            if (string.IsNullOrWhiteSpace(request.TenTheLoai))
                return BadRequest("Tên thể loại không được để trống!");

            // Gọi Service để cập nhật
            int ketQua = await _service.SuaAsync(
                id, request.TenTheLoai);

            if (ketQua == 0)
                return NotFound("Không tìm thấy thể loại!");

            if (ketQua == 2)
                return Conflict("Tên thể loại đã tồn tại!");

            return Ok("Cập nhật thể loại thành công!");
        }

        // DELETE: api/theloai/9
        // Xóa thể loại theo mã
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            int ketQua = await _service.XoaAsync(id);

            if (ketQua == 0)
                return NotFound("Không tìm thấy thể loại!");

            if (ketQua == 2)
                return Conflict("Thể loại đang được sử dụng, không thể xóa!");

            return NoContent();
        }





    }
}
