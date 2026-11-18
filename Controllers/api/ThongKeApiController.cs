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
    }
}
