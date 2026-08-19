using Microsoft.AspNetCore.Mvc;

namespace EcomAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HealthController : ControllerBase
    {
        /// <summary>
        /// Health check endpoint.
        /// </summary>
        /// <returns>Returns 200 OK if the application is alive.</returns>
        [HttpGet]
        public IActionResult Get()
        {
            return Ok();
        }

        [HttpGet("result")]
        public IActionResult GetResult()
        {
            return Ok("Result");
        }

        [HttpGet("GetJSOn")]
        public IActionResult GetJSOn()
        {
            //
            return Ok("GetJSOn");
        }
    }
}