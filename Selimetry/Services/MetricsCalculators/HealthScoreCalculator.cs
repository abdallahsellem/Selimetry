using Selimetry.Models;

namespace Selimetry.Services.MetricsCalculators
{
    public class HealthScoreCalculator : IMetricCalculator
    {
        public string MetricCategory => "HealthScore";

        public Task<List<Metric>> CalculateMetricsAsync(List<Log> logs, DateTime timestamp)
        {
            var metrics = logs
                .GroupBy(l => new { l.ServiceName, l.Environment })
                .Select(g => new Metric
                {
                    ServiceName = g.Key.ServiceName,
                    MetricName = "HealthScore",
                    Timestamp = timestamp,
                    CpuUsage = Math.Max(0, Math.Min(100,
                        100 - (g.Count() > 0
                            ? (g.Count(l => l.Level == "Error") * 1.0 + g.Count(l => l.Level == "Warning") * 0.5) * 100.0 / g.Count()
                            : 0))),
                    Environment = g.Key.Environment ?? "Unknown",
                    RequestCount = 0,
                    ErrorCount = 0,
                    MemoryUsage = 0,
                    AverageResponseTime = 0
                })
                .ToList();

            return Task.FromResult(metrics);
        }
    }
}
