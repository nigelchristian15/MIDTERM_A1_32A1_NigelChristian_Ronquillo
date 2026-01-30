using Microsoft.AspNetCore.Mvc;

namespace Auth_Level1_Basic_SQLite.Controllers
{
    [ApiController]
    [Route("api/test")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Authorized request!");
        }
    }
}
