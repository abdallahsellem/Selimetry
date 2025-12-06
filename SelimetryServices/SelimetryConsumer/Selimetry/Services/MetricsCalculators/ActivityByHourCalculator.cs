using Selimetry.Models;
using Selimetry.Services.BackGroundServices;
namespace Selimetry.Services.MetricsCalculators
{
    public class ActivityByHourCalculator : IMetricCalculator
    {
        public string MetricCategory => "ActivityByHour";

        public Task<List<Metric>> CalculateMetricsAsync(List<Log> logs, DateTime timestamp)
        {
            var metrics = logs
                .GroupBy(l => new { l.ServiceName, l.Environment, l.Timestamp.Hour })
                .Select(g => new Metric
                {
                    ServiceName = g.Key.ServiceName,
                    MetricName = $"ActivityHour{g.Key.Hour:D2}",
                    Timestamp = timestamp,
                    RequestCount = g.Count(),
                    Environment = g.Key.Environment ?? "Unknown",
                    ErrorCount = 0,
                    CpuUsage = 0,
                    MemoryUsage = 0,
                    AverageResponseTime = 0
                })
                .ToList();

            return Task.FromResult(metrics);
        }
    }
}
