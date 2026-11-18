using LibraryManagement.DTOs;
using LibraryManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers.Api
{
    [ApiController]
    [Route("api/cuonsach")]
    [Tags("Quản lý cuốn sách")]
    public class CuonSachApiController : ControllerBase
    {
        private readonly CuonSachService _service;

        public CuonSachApiController(CuonSachService service)
        {
            _service = service;
        }

        // GET: api/cuonsach
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var danhSach = await _service.LayDanhSachAsync();
            return Ok(danhSach);
        }

        // GET: api/cuonsach/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var cuonSach = await _service.LayTheoMaAsync(id);

            if (cuonSach == null)
                return NotFound("Không tìm thấy cuốn sách!");

            return Ok(cuonSach);
        }

        // POST: api/cuonsach
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] TaoCuonSachRequest request)
        {
            var cuonSach = await _service.ThemAsync(request.MaDauSach);

            if (cuonSach == null)
                return BadRequest(
                    "Đầu sách không tồn tại hoặc đã ngừng sử dụng!");

            return CreatedAtAction(
                nameof(GetById),
                new { id = cuonSach.MaCuonSach },
                await _service.LayTheoMaAsync(cuonSach.MaCuonSach)
            );
        }

        // PUT: api/cuonsach/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id, [FromBody] SuaCuonSachRequest request)
        {
            int ketQua = await _service.SuaAsync(
                id, request.TrangThai);

            if (ketQua == 0)
                return NotFound("Không tìm thấy cuốn sách!");

            if (ketQua == 2)
                return Conflict(
                    "Cuốn sách đang được mượn, không thể sửa!");

            if (ketQua == 3)
                return BadRequest(
                    "Trạng thái chỉ được là CON, HONG hoặc MAT!");

            return Ok(await _service.LayTheoMaAsync(id));
        }

        // DELETE: api/cuonsach/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            int ketQua = await _service.XoaAsync(id);

            if (ketQua == 0)
                return NotFound("Không tìm thấy cuốn sách!");

            if (ketQua == 2)
                return Conflict(
                    "Cuốn sách có lịch sử mượn hoặc đang được mượn!");

            return NoContent();
        }
    }
}
