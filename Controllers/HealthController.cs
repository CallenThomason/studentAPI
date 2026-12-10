
using Microsoft.AspNetCore.Mvc;

namespace studentAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public ActionResult ApiCheck()
        {
            return Ok("Api is running"); 
        }
    }
}