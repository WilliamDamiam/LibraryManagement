using LibraryManagement.DTOs;
using LibraryManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers.Api
{
    [ApiController]
    [Route("api/phieumuon")]
    [Tags("Quản lý mượn sách")]
    public class PhieuMuonApiController : ControllerBase
    {
        private readonly PhieuMuonService _service;

        public PhieuMuonApiController(PhieuMuonService service)
        {
            _service = service;
        }

        // GET: api/phieumuon
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var danhSach = await _service.LayDanhSachAsync();
            return Ok(danhSach);
        }

        // GET: api/phieumuon/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var phieu = await _service.LayTheoMaAsync(id);

            if (phieu == null)
                return NotFound("Không tìm thấy phiếu mượn!");

            return Ok(phieu);
        }

        // POST: api/phieumuon
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] TaoPhieuMuonRequest request)
        {
            var (maPhieu, httpCode, thongBao) =
                await _service.MuonSachAsync(request);

            if (httpCode == 400)
                return BadRequest(thongBao);

            if (httpCode == 404)
                return NotFound(thongBao);

            if (httpCode == 409)
                return Conflict(thongBao);

            var phieu = await _service.LayTheoMaAsync(maPhieu);

            return CreatedAtAction(
                nameof(GetById),
                new { id = maPhieu },
                phieu
            );
        }

        // POST: api/phieumuon/9/tra
        // Trả một cuốn sách thuộc phiếu mượn
        [HttpPost("{id}/tra")]
        public async Task<IActionResult> TraSach(
            int id, [FromBody] TraSachRequest request)
        {
            var ketQua = await _service.TraSachAsync(
                id, request.MaCuonSach);

            if (ketQua.HttpCode == 400)
                return BadRequest(ketQua.ThongBao);

            if (ketQua.HttpCode == 404)
                return NotFound(ketQua.ThongBao);

            if (ketQua.HttpCode == 409)
                return Conflict(ketQua.ThongBao);

            return Ok(new
            {
                MaPhieuMuon = id,
                MaCuonSach = request.MaCuonSach,
                ThongBao = ketQua.ThongBao,
                NgayTraThucTe = ketQua.NgayTra,
                SoNgayTre = ketQua.SoNgayTre,
                TienPhat = ketQua.TienPhat,
                TrangThai = "CON"
            });
        }



    }
}
