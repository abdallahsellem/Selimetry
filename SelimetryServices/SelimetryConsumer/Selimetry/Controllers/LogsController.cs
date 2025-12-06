using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Selimetry.DTO;
using Selimetry.Repositories;
using Selimetry.Models;

namespace Selimetry.Controllers
{
    [Route("api/")]
    [ApiController]
    public class LogsController : ControllerBase
    {
        public readonly LogsRepository _logsRepository;
        public readonly IMapper _mappers;
        public LogsController(LogsRepository logsRepository, IMapper mapper)
        {
            _logsRepository = logsRepository;
            _mappers = mapper;
        }

        // Accept each query parameter explicitly so ASP.NET Core binds them reliably.
        [HttpGet("logs")]
        public async Task<IActionResult> GetLogs(
            [FromQuery] string? serviceName,
            [FromQuery] string? level,
            [FromQuery] string? environment,
            [FromQuery] string? message,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] bool? hasException,
            [FromQuery] int? id)
        {
            // Map query parameters into the existing DTO (which has public fields).
            var parameters = new LogsQueryParamtersDTO
            {
                serviceName = serviceName,
                level = level,
                environment = environment,
                message = message,
                startDate = startDate,
                endDate = endDate,
                hasException = hasException,
                id = id
            };


            var logs = await _logsRepository.GetLogsAsync(parameters);

            return Ok(logs);
        }

        [HttpPost("logs")]
        public async Task<IActionResult> CreateLog([FromBody] List<LogsDTO> logsDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            List<Log> logs = logsDto.Select(dto => _mappers.Map<Log>(dto)).ToList();
           await  _logsRepository.CreateLogsAsync(logs);
            // Placeholder logic to save the log
            // In a real application, you would save to the database here
            return CreatedAtAction(nameof(GetLogs), logsDto); // Assuming the new log gets ID 1
        }

    }
}
