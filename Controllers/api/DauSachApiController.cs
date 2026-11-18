using LibraryManagement.DTOs;
using LibraryManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers.api
{
    [ApiController]
    [Route("api/dausach")]
    [Tags("Quản lý đầu sách")]
    public class DauSachApiController : ControllerBase
    {
        private readonly DauSachService _service;

        public DauSachApiController(DauSachService service)
        {
            _service = service;
        }

        // GET: api/dausach
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var danhSach = await _service.LayDanhSachAsync();
            return Ok(danhSach);
        }

        // GET: api/dausach/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var sach = await _service.LayTheoMaAsync(id);

            if (sach == null)
                return NotFound("Không tìm thấy đầu sách!");

            return Ok(sach);
        }

        // POST: api/dausach
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] DauSachRequest request)
        {
            string? loi = await _service.KiemTraAsync(request);

            if (loi == "ISBN đã tồn tại!")
                return Conflict(loi);

            if (loi != null)
                return BadRequest(loi);

            var sach = await _service.ThemAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = sach.MaDauSach },
                await _service.LayTheoMaAsync(sach.MaDauSach)
            );
        }

        // PUT: api/dausach/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id, [FromBody] DauSachRequest request)
        {
            string? loi = await _service.KiemTraAsync(request, id);

            if (loi == "ISBN đã tồn tại!")
                return Conflict(loi);

            if (loi != null)
                return BadRequest(loi);

            bool thanhCong = await _service.SuaAsync(id, request);

            if (!thanhCong)
                return NotFound("Không tìm thấy đầu sách!");

            return Ok(await _service.LayTheoMaAsync(id));
        }

        // DELETE: api/dausach/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            int ketQua = await _service.XoaAsync(id);

            if (ketQua == 0)
                return NotFound("Không tìm thấy đầu sách!");

            if (ketQua == 2)
                return Conflict(
                    "Đầu sách đã có cuốn sách, không thể xóa!");

            return NoContent();
        }
    }
}
