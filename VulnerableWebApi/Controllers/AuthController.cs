using Microsoft.AspNetCore.Mvc;
using VulnerableWebApi.Services;

namespace VulnerableWebApi.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public IActionResult Login(string username, string password)
        {
            if (_authService.Login(username, password))
            {
                return Ok("Login successful");
            }

            return Unauthorized("Invalid credentials");
        }
    }
}
