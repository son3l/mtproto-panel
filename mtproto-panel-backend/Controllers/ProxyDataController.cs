using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using mtproto_panel_domain.Services;


namespace mtproto_panel_backend.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles ="Admin")]
    [ApiController]
    public class ProxyDataController(TelemtApiService telemtApiService) : ControllerBase
    {
        private readonly TelemtApiService _telemtApiService = telemtApiService;
        [HttpGet("summary")]
        public async Task<IActionResult> GetSummaryData()
        {
            var data = await _telemtApiService.GetSummaryProxyData();
            return Ok(data);
        }
        [HttpGet("upstreams")]
        public async Task<IActionResult> GetUpstreamsData()
        {
            var data = await _telemtApiService.GetUpstreamsData();
            return Ok(data);
        }
        [HttpGet("system-info")]
        public async Task<IActionResult> GetSystemInfo()
        {
            var data = await _telemtApiService.GetSystemInfo();
            return Ok(data);
        }
        [HttpGet("me-pool-state")]
        public async Task<IActionResult> GetMePoolState()
        {
            var data = await _telemtApiService.GetMePoolState();
            return Ok(data);
        }
    }
}
