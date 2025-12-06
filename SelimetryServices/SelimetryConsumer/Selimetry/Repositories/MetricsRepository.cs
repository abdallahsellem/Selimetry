using Microsoft.EntityFrameworkCore;
using Selimetry.DBContext;
using Selimetry.DTO;
using Selimetry.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Selimetry.Repositories
{
    public class MetricRepository 
    {
        private readonly ApplicationDbContext _context;

        public MetricRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Metric>> GetAllAsync()
        {
            return await _context.Metrics.AsNoTracking().ToListAsync();
        }

        public async Task<IEnumerable<Metric>> GetFilteredAsync(MetricsQueryParametersDTO query)
        {
            var metrics = _context.Metrics.AsQueryable();
            if (query.Id.HasValue)
                metrics = metrics.Where(m => m.ServiceName == query.ServiceName);

            if (!string.IsNullOrEmpty(query.ServiceName))
                metrics = metrics.Where(m => m.ServiceName == query.ServiceName);

            if (!string.IsNullOrEmpty(query.MetricName))
                metrics = metrics.Where(m => m.MetricName == query.MetricName);

            if (!string.IsNullOrEmpty(query.Environment))
                metrics = metrics.Where(m => m.Environment == query.Environment);

            if (query.From.HasValue)
                metrics = metrics.Where(m => m.Timestamp >= query.From.Value);

            if (query.To.HasValue)
                metrics = metrics.Where(m => m.Timestamp <= query.To.Value);

            return await metrics.AsNoTracking().ToListAsync();
        }


        public async Task<Boolean> DeleteAsync(MetricsQueryParametersDTO query)
        {
            var metrics = _context.Metrics.AsQueryable();
            if (query.Id.HasValue)
                metrics = metrics.Where(m => m.ServiceName == query.ServiceName);

            if (!string.IsNullOrEmpty(query.ServiceName))
                metrics = metrics.Where(m => m.ServiceName == query.ServiceName);

            if (!string.IsNullOrEmpty(query.MetricName))
                metrics = metrics.Where(m => m.MetricName == query.MetricName);

            if (!string.IsNullOrEmpty(query.Environment))
                metrics = metrics.Where(m => m.Environment == query.Environment);

            if (query.From.HasValue)
                metrics = metrics.Where(m => m.Timestamp >= query.From.Value);

            if (query.To.HasValue)
                metrics = metrics.Where(m => m.Timestamp <= query.To.Value);
            if (metrics != null)
            {
                _context.Metrics.RemoveRange(metrics);
                await _context.SaveChangesAsync();
                return true;

            }
            else
            {
                return false;
            }
        }

        
    }
}
