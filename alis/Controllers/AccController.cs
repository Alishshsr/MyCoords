using alis.Application.Services;
using alis.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace alis.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class AccController : ControllerBase
    {
        private readonly AccService _accService;

        public AccController(AccService accService)
        {
            _accService = accService;
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var (success, message, token) = await _accService.LoginAsync(email, password);
            if (!success)
                return BadRequest(message);

            return Ok(new { token, message });
        }

        [HttpPost]
        public async Task<IActionResult> Register(User user)
        {
            var (success, message, createdUser) = await _accService.RegisterAsync(user);
            if (!success)
                return BadRequest(message);

            return Ok(createdUser);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Get(Guid id)
        {
            var user = await _accService.GetAsync(id);
            if (user == null)
                return NotFound("Пользователь не найден");

            return Ok(user);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _accService.GetAllAsync();
            return Ok(users);
        }

        [Authorize]
        [HttpPut]
        public async Task<IActionResult> Update(Guid id, string email)
        {
            var (success, message, user) = await _accService.UpdateAsync(id, email);
            if (!success)
                return BadRequest(message);

            return Ok(user);
        }
    }
}