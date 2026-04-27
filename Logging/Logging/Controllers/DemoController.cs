using Microsoft.AspNetCore.Mvc;

namespace Logging.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class DemoController : ControllerBase
    {
        private readonly ILogger<DemoController> _logger;

        public DemoController(ILogger<DemoController> logger)
        {
            _logger = logger;
        }

        [HttpGet("{num}")]
        public IActionResult CheckNumber(int num)
        {
            _logger.LogInformation("API called with number: {num}", num);

            if (num < 0)
            {
                _logger.LogWarning("Negative number received: {num}", num);
                return BadRequest("Number should be positive");
            }

            try
            {
                int result = 100 / num;

                _logger.LogInformation("Division successful. Result: {result}", result);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while dividing with {num}", num);
                return StatusCode(500, "Internal Server Error");
            }
        }
    }
}
