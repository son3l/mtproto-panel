using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using mtproto_panel_backend.Services;
using mtproto_panel_domain.Dto;
using mtproto_panel_domain.Services;
using System.Security.Cryptography;

namespace mtproto_panel_backend.Controllers
{
    [ApiController]
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    public class UsersController(UserService service, ConfigService configService) : ControllerBase
    {
        private readonly UserService _userService = service;
        private readonly ConfigService _configService = configService;

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Get()
        {
            var users = await _userService.GetAllAsync();
            if (users.Count == 0)
                return NoContent();
            return Ok(users);
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<IActionResult> Create(CreateUserDto user)
        {
            if (!user.IsValid())
                return BadRequest("Invalid user data.");
            return CreatedAtAction(nameof(Get), await _userService.CreateAsync(user));
        }
        [HttpDelete("{id:long}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Delete(long id)
        {
            await _userService.DeleteAsync(id);
            return NoContent();
        }
        [HttpPut("{id:long}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Update(long id, UpdateUserDto user)
        {
            var result = await _userService.UpdateAsync(id, user);
            if (result == null) return NotFound();

            return Ok(result);
        }
        [HttpGet("save-changes")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> GenerateConfig()
        {
            await _configService.GenerateConfigAsync();
            return NoContent();
        }
        [HttpGet("generate-secret")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GenerateSecret()
        {
            return Ok(new { secret = Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLower() });
        }
    }
}
