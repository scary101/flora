using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace flora.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet("hello")]
        public IActionResult Hello()
        {
            return Content("Flora API is working!");
        }
    }
}
