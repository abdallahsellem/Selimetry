using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Selimetry.DTO;

namespace Selimetry.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MetricsController : ControllerBase
    {
        [HttpGet("api/metrics")]
        public IActionResult GetLogs()
        {
            // Placeholder logic to retrieve logs
            var logs = new[]
            {
                new { Id = 1, Message = "metrics entry 1", Timestamp = DateTime.UtcNow },
                new { Id = 2, Message = "metrics entry 2", Timestamp = DateTime.UtcNow }
            };
            return Ok(logs);
        }
        [HttpPost("api/metrics")]
        public IActionResult CreateLog([FromBody] MetricsDTO metricDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            // Placeholder logic to save the log
            // In a real application, you would save to the database here
            return CreatedAtAction(nameof(GetLogs), new { id = 1 }, metricDTO); // Assuming the new log gets ID 1
        }
    }
}
