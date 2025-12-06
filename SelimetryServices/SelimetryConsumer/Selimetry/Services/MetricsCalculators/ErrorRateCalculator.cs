using Selimetry.Models;

namespace Selimetry.Services.MetricsCalculators
{
    public class ErrorRateCalculator : IMetricCalculator
    {
        public string MetricCategory => "ErrorRate";

        public Task<List<Metric>> CalculateMetricsAsync(List<Log> logs, DateTime timestamp)
        {
            var metrics = logs
                .GroupBy(l => new { l.ServiceName, l.Environment })
                .Select(g => new Metric
                {
                    ServiceName = g.Key.ServiceName,
                    MetricName = "ErrorRate",
                    Timestamp = timestamp,
                    RequestCount = g.Count(),
                    ErrorCount = g.Count(l => l.Level == "Error"),
                    CpuUsage = g.Count() > 0 ? g.Count(l => l.Level == "Error") * 100.0 / g.Count() : 0,
                    Environment = g.Key.Environment ?? "Unknown",
                    MemoryUsage = 0,
                    AverageResponseTime = 0
                })
                .ToList();

            return Task.FromResult(metrics);
        }
    }
}
