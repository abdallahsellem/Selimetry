using Microsoft.EntityFrameworkCore;
using Selimetry.DBContext;
using Selimetry.DTO;
using Selimetry.Models;
namespace Selimetry.Repositories
{
    public class LogsRepository
    {
        private readonly ApplicationDbContext _context;
        public LogsRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateLogsAsync(List<Log> logs)
        {
            if (logs == null || !logs.Any())
            {
                Console.WriteLine("WARNING: No logs to save - list is null or empty");
                return;
            }

            Console.WriteLine($"Attempting to save {logs.Count} logs");

            try
            {
                await _context.Logs.AddRangeAsync(logs);
                var savedCount = await _context.SaveChangesAsync();
                Console.WriteLine($"Successfully saved {savedCount} log entries");
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"Database update error: {ex.Message}");
                Console.WriteLine($"Inner exception: {ex.InnerException?.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving logs: {ex.Message}");
                throw;
            }
        }
        public async Task<List<Log>> GetLogsAsync(LogsQueryParamtersDTO parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }
            var query = _context.Logs.AsQueryable();
            if (!(parameters.id==null))
            {
                query = query.Where(obj => obj.Id == parameters.id);
            }
            if (!string.IsNullOrEmpty(parameters.serviceName))
            {
                query = query.Where(obj => obj.ServiceName == parameters.serviceName);
            }
            if (!string.IsNullOrEmpty(parameters.level))
            {
                query = query.Where(obj => obj.Level == parameters.level);
            }
            if (!string.IsNullOrEmpty(parameters.environment))
            {
                query = query.Where(obj => obj.Environment == parameters.environment);
            }
            if (!string.IsNullOrEmpty(parameters.message))
            {
                query = query.Where(obj => obj.Message.Contains(parameters.message));
            }
            if (parameters.startDate.HasValue)
            {
                query = query.Where(obj => obj.Timestamp >= parameters.startDate.Value);
            }
            if (parameters.endDate.HasValue)
            {
                query = query.Where(obj => obj.Timestamp <= parameters.endDate.Value);
            }

            return await query.ToListAsync();
        }
    }
}
