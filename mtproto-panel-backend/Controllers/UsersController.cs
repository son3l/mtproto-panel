using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using mtproto_panel_domain.Dto;
using mtproto_panel_domain.Extensions;
using mtproto_panel_domain.Services;
using System.Security.Cryptography;

namespace mtproto_panel_backend.Controllers
{
    [ApiController]
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    public class UsersController(TelemtApiService telemtApiService) : ControllerBase
    {
        private readonly TelemtApiService _telemtApiService = telemtApiService;

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Get()
        {
            var users = (await _telemtApiService.GetAllUsers()).Select(u => u.ToEntity()).ToList();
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

            var apiOk = await _telemtApiService.CreateUser(user.ToApi());
            if (!apiOk)
                return BadRequest("Telemt error");
            return CreatedAtAction(nameof(Get), user);
        }
        [HttpDelete("{userName}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Delete(string userName)
        {
            var apiResult = await _telemtApiService.DeleteUser(userName);
            if (!apiResult)
                return BadRequest("Telemt error");
            return NoContent();
        }
        [HttpPut("{userName}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Update(string userName, UpdateUserDto user)
        {
            var apiOk = await _telemtApiService.UpdateUser(
                user.ToApiPatch(),
                userName
            );

            if (!apiOk)
                return BadRequest("Telemt error");

            return Ok(user);
        }
        [HttpGet("generate-secret")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GenerateSecret()
        {
            return Ok(new { secret = Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLower() });
        }
    }
}
