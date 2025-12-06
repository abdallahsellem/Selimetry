using Microsoft.EntityFrameworkCore;
using Selimetry.DBContext;
using Selimetry.Models;

namespace Selimetry.Services.BackGroundServices
{
    public class MetricComparisonService
    {
        public async Task<bool> HasMetricChanged(ApplicationDbContext context, Metric newMetric)
        {
            var lastMetric = await context.Metrics
                .Where(m => m.ServiceName == newMetric.ServiceName &&
                           m.MetricName == newMetric.MetricName)
                .OrderByDescending(m => m.Timestamp)
                .FirstOrDefaultAsync();

            if (lastMetric == null)
                return true;

            bool hasChanged = lastMetric.RequestCount != newMetric.RequestCount ||
                              lastMetric.ErrorCount != newMetric.ErrorCount ||
                              Math.Abs(lastMetric.CpuUsage - newMetric.CpuUsage) > 0.01 ||
                              Math.Abs(lastMetric.MemoryUsage - newMetric.MemoryUsage) > 0.01 ||
                              Math.Abs(lastMetric.AverageResponseTime - newMetric.AverageResponseTime) > 0.01;

            return hasChanged;
        }

        public async Task<List<Metric>> FilterChangedMetrics(ApplicationDbContext context, List<Metric> newMetrics)
        {
            var changedMetrics = new List<Metric>();

            foreach (var metric in newMetrics)
            {
                if (await HasMetricChanged(context, metric))
                {
                    changedMetrics.Add(metric);
                }
            }

            return changedMetrics;
        }
    }
}
