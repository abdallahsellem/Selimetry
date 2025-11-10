using Selimetry.Models;

namespace Selimetry.Services.MetricsCalculators
{
    public class ExceptionRateCalculator : IMetricCalculator
    {
        public string MetricCategory => "ExceptionRate";

        public Task<List<Metric>> CalculateMetricsAsync(List<Log> logs, DateTime timestamp)
        {
            var metrics = logs
                .GroupBy(l => new { l.ServiceName, l.Environment })
                .Select(g => new Metric
                {
                    ServiceName = g.Key.ServiceName,
                    MetricName = "ExceptionRate",
                    Timestamp = timestamp,
                    RequestCount = g.Count(),
                    ErrorCount = g.Count(l => !string.IsNullOrEmpty(l.Exception)),
                    CpuUsage = g.Count() > 0 ? g.Count(l => !string.IsNullOrEmpty(l.Exception)) * 100.0 / g.Count() : 0,
                    Environment = g.Key.Environment ?? "Unknown",
                    MemoryUsage = 0,
                    AverageResponseTime = 0
                })
                .ToList();

            return Task.FromResult(metrics);
        }
    }
}
