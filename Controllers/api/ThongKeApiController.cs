using LibraryManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers.Api
{
    [ApiController]
    [Route("api/thongke")]
    [Tags("Thống kê thư viện")]
    public class ThongKeApiController : ControllerBase
    {
        private readonly ThongKeService _service;

        public ThongKeApiController(ThongKeService service)
        {
            _service = service;
        }

        // GET: api/thongke/tongquan
        [HttpGet("tongquan")]
        public async Task<IActionResult> GetTongQuan()
        {
            var thongKe = await _service.LayTongQuanAsync();
            return Ok(thongKe);
        }

        // GET: api/thongke/quahan
        [HttpGet("quahan")]
        public async Task<IActionResult> GetQuaHan()
        {
            var danhSach = await _service.LayQuaHanAsync();
            return Ok(danhSach);
        }

        [HttpGet("sach-muon-nhieu")]
        public async Task<IActionResult> GetSachMuonNhieu()
        {
            return Ok(await _service.LaySachMuonNhieuAsync());
        }

        [HttpGet("theo-thang")]
        public async Task<IActionResult> GetTheoThang([FromQuery] int? thang, [FromQuery] int? nam)
        {
            DateTime homNay = NgayThuVien.HomNay();
            int thangThongKe = thang ?? homNay.Month;
            int namThongKe = nam ?? homNay.Year;

            if (thangThongKe < 1 || thangThongKe > 12)
                return BadRequest("Tháng thống kê phải từ 1 đến 12!");

            if (namThongKe < 1000 || namThongKe > 9999)
                return BadRequest("Năm thống kê phải từ 1000 đến 9999!");

            return Ok(await _service.LayTheoThangAsync(thangThongKe, namThongKe));
        }
    }
}
