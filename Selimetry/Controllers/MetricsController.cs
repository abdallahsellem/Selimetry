using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Selimetry.DTO;
using Selimetry.Models;
using Selimetry.Repositories;

namespace Selimetry.Controllers
{
    [Route("api/metrics")]
    [ApiController]
    public class MetricsController : ControllerBase
    {
        private readonly MetricRepository _repository;

        public MetricsController(MetricRepository repository)
        {
            _repository = repository;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Metric>>> GetAll([FromQuery] MetricsQueryParametersDTO query)
        {
            var metrics = await _repository.GetFilteredAsync(query);
            return Ok(metrics);
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete([FromQuery] MetricsQueryParametersDTO query)
        {
            bool existing =await _repository.DeleteAsync(query);
            if (existing == false)
                return NotFound();
            return Ok();
        }
    
}
}
