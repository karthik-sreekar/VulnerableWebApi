using Microsoft.AspNetCore.Mvc;

namespace VulnerableWebApi.Controllers
{
    [ApiController]
    [Route("api/files")]
    public class FileController : ControllerBase
    {
        [HttpPost("upload")]
        public IActionResult Upload(string fileName, [FromBody] byte[] fileBytes)
        {
            System.IO.File.WriteAllBytes("uploads/" + fileName, fileBytes);

            return Ok("File uploaded");
        }
    }
}
