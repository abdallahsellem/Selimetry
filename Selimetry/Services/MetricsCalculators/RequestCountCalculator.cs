using Selimetry.Models;

namespace Selimetry.Services.MetricsCalculators
{
    public class RequestCountCalculator : IMetricCalculator
    {
        public string MetricCategory => "RequestCount";

        public Task<List<Metric>> CalculateMetricsAsync(List<Log> logs, DateTime timestamp)
        {
            var metrics = logs
                .GroupBy(l => new { l.ServiceName, l.Environment })
                .Select(g => new Metric
                {
                    ServiceName = g.Key.ServiceName,
                    MetricName = "RequestCount",
                    Timestamp = timestamp,
                    RequestCount = g.Count(),
                    ErrorCount = g.Count(l => l.Level == "Error"),
                    Environment = g.Key.Environment ?? "Unknown",
                    CpuUsage = 0,
                    MemoryUsage = 0,
                    AverageResponseTime = 0
                })
                .ToList();

            return Task.FromResult(metrics);
        }
    }
}
