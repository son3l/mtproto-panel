using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using mtproto_panel_domain.Services;

namespace mtproto_panel_backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _auth;

        public AuthController(AuthService auth)
        {
            _auth = auth;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(mtproto_panel_domain.Dto.LoginRequest req)
        {
            var token = await _auth.Login(req.Username, req.Password);
            return Ok(new { token });
        }
    }
}
