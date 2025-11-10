using Microsoft.EntityFrameworkCore;
using Selimetry.DBContext;
using Selimetry.Models;
using Selimetry.DTO;

namespace Selimetry.Repositories
{
    public class MetricsRepository
    {
        private readonly ApplicationDbContext _context;
        public MetricsRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Metric>> GetMetricsAsync(MetricsQueryParametersDTO parameters)
        {
            var query = _context.Metrics.AsQueryable();

            if (!string.IsNullOrEmpty(parameters.ServiceName))
                query = query.Where(m => m.ServiceName == parameters.ServiceName);

            if (!string.IsNullOrEmpty(parameters.Environment))
                query = query.Where(m => m.Environment == parameters.Environment);

            if (parameters.From.HasValue)
                query = query.Where(m => m.Timestamp >= parameters.From.Value);

            if (parameters.To.HasValue)
                query = query.Where(m => m.Timestamp <= parameters.To.Value);

            return await query.OrderByDescending(m => m.Timestamp).ToListAsync();
        }


    }
}
