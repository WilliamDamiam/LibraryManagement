using LibraryManagement.DTOs;
using LibraryManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers.Api
{
    [ApiController]
    [Route("api/docgia")]
    [Tags("Quản lý độc giả")]
    public class DocGiaApiController : ControllerBase
    {
        private readonly DocGiaService _service;

        public DocGiaApiController(DocGiaService service)
        {
            _service = service;
        }

        // GET: api/docgia
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var danhSach = await _service.LayDanhSachAsync();
            return Ok(danhSach);
        }

        // GET: api/docgia/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var docGia = await _service.LayTheoMaAsync(id);

            if (docGia == null)
                return NotFound("Không tìm thấy độc giả!");

            return Ok(docGia);
        }

        // POST: api/docgia
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] DocGiaRequest request)
        {
            string? loi = await _service.KiemTraAsync(request);

            if (loi == "Email đã tồn tại!")
                return Conflict(loi);

            if (loi != null)
                return BadRequest(loi);

            var docGia = await _service.ThemAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = docGia.MaDocGia },
                docGia
            );
        }

        // PUT: api/docgia/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id, [FromBody] DocGiaRequest request)
        {
            string? loi = await _service.KiemTraAsync(request, id);

            if (loi == "Email đã tồn tại!")
                return Conflict(loi);

            if (loi != null)
                return BadRequest(loi);

            int ketQua = await _service.SuaAsync(id, request);

            if (ketQua == 0)
                return NotFound("Không tìm thấy độc giả!");

            if (ketQua == 2)
                return Conflict(
                    "Độc giả đang mượn sách, không thể ngừng hoạt động!");

            return Ok(await _service.LayTheoMaAsync(id));
        }

        // DELETE: api/docgia/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            int ketQua = await _service.XoaAsync(id);

            if (ketQua == 0)
                return NotFound("Không tìm thấy độc giả!");

            if (ketQua == 2)
                return Conflict(
                    "Độc giả đã có lịch sử mượn sách, không thể xóa!");

            return NoContent();
        }
    }
}
