using Microsoft.AspNetCore.Mvc;
using VulnerableWebApi.Services;

namespace VulnerableWebApi.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly DatabaseService _databaseService;

        public UsersController(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        [HttpGet("exists")]
        public IActionResult UserExists(string username, string password)
        {
            bool exists = _databaseService.UserExists(username, password);
            return Ok(exists);
        }
    }
}
