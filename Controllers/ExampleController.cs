using API.Models.Dto;
using JuegoFramework.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("example")]
    [Response]
    public class ExampleController : ControllerBase
    {
        // GET
        [HttpGet("helloWorld")]
        public IActionResult HelloWorld()
        {
            // Return a simple "Hello World" message with a success response
            return ApiResponse.setResponse("SUCCESS", "Hello World!");
        }

        // POST
        [HttpPost("helloUser")]
        [Consumes("application/x-www-form-urlencoded", "application/json")]
        public IActionResult HelloUser(ExampleRequestDto requestDto)
        {
            // Return a simple "Hello User" message with a success response
            return ApiResponse.setResponse("SUCCESS", $"Hello User: {requestDto.Username}");
        }
    }
}
