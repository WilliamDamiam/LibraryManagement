using LibraryManagement.Models;
using LibraryManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers.api
{
    // Nhóm API quản lý tác giả
    [ApiController]
    [Route("api/tacgia")]
    [Tags("Quản lý tác giả")]
    public class TacGiaApiController : ControllerBase
    {
        private readonly TacGiaService _service;

        public TacGiaApiController(TacGiaService service)
        {
            _service = service;
        }

        // GET: api/tacgia
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var danhSach = await _service.LayDanhSachAsync();
            return Ok(danhSach);
        }

        // GET: api/tacgia/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var tacGia = await _service.LayTheoMaAsync(id);

            if (tacGia == null)
                return NotFound("Không tìm thấy tác giả!");

            return Ok(tacGia);
        }

        // POST: api/tacgia
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TacGia request)
        {
            if (string.IsNullOrWhiteSpace(request.TenTacGia))
                return BadRequest("Tên tác giả không được để trống!");

            var tacGia = await _service.ThemAsync(request.TenTacGia);

            return CreatedAtAction(
                nameof(GetById),
                new { id = tacGia.MaTacGia },
                tacGia
            );
        }

        // PUT: api/tacgia/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id, [FromBody] TacGia request)
        {
            if (string.IsNullOrWhiteSpace(request.TenTacGia))
                return BadRequest("Tên tác giả không được để trống!");

            bool thanhCong = await _service.SuaAsync(
                id, request.TenTacGia);

            if (!thanhCong)
                return NotFound("Không tìm thấy tác giả!");

            return Ok("Cập nhật tác giả thành công!");
        }

        // DELETE: api/tacgia/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            int ketQua = await _service.XoaAsync(id);

            if (ketQua == 0)
                return NotFound("Không tìm thấy tác giả!");

            if (ketQua == 2)
                return Conflict(
                    "Tác giả đang liên kết với đầu sách, không thể xóa!");

            return NoContent();
        }
    }
}
