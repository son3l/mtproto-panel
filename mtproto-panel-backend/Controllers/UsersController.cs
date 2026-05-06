using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mtproto_panel_backend.Services;
using mtproto_panel_domain.Dto;
using mtproto_panel_domain.Dto.TelemtAPI;
using mtproto_panel_domain.Extensions;
using mtproto_panel_domain.Services;
using System.Security.Cryptography;
using System.Text.Json;

namespace mtproto_panel_backend.Controllers
{
    [ApiController]
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    public class UsersController(UserService service, ConfigService configService, TelemtApiService telemtApiService) : ControllerBase
    {
        private readonly UserService _userService = service;
        private readonly ConfigService _configService = configService;
        private readonly TelemtApiService _telemtApiService = telemtApiService;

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

            var apiOk = await _telemtApiService.CreateUser(user.ToApi());
            if (!apiOk)
                return BadRequest("Telemt error");

            var created = await _userService.CreateAsync(user);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }
        [HttpDelete("{id:long}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Delete(long id)
        {
            var user = await _userService.GetUserById(id);
            if (user == null)
                return NotFound();

            var apiResult = await _telemtApiService.DeleteUser(user.Name);
            if (!apiResult)
                return BadRequest("Telemt error");

            using var transaction = await _userService.db.Database.BeginTransactionAsync();
            try
            {
                var dbResult = await _userService.DeleteAsync(id);
                if (dbResult == 0)
                    return BadRequest("Db delete error");

                await transaction.CommitAsync();
                return NoContent();
            }
            catch
            {
                await transaction.RollbackAsync();
                return BadRequest("Db delete error");
            }
        }
        [HttpPut("{id:long}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Update(long id, UpdateUserDto user)
        {
            var existing = await _userService.GetUserById(id);
            if (existing == null)
                return NotFound();

            var apiOk = await _telemtApiService.UpdateUser(
                user.ToApiPatch(),
                existing.Name
            );

            if (!apiOk)
                return BadRequest("Telemt error");

            var updated = await _userService.UpdateAsync(id, user);
            return Ok(updated);
        }
        [HttpPost("save-changes")]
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
        [HttpGet("get-url/{username}")]
        public async Task<IActionResult> GetUrl(string username)
        {
            string? link = await _telemtApiService.GetUserUrl(username);
            if (link == null)
                return NotFound();
            return Ok(new { link });
        }
    }
}
