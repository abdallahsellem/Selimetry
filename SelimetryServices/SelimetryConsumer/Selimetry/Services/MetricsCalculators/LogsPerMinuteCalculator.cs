using Selimetry.Models;

namespace Selimetry.Services.MetricsCalculators
{
    public class LogsPerMinuteCalculator : IMetricCalculator
    {
        private readonly TimeSpan _aggregationWindow;

        public LogsPerMinuteCalculator(TimeSpan aggregationWindow)
        {
            _aggregationWindow = aggregationWindow;
        }

        public string MetricCategory => "LogsPerMinute";

        public Task<List<Metric>> CalculateMetricsAsync(List<Log> logs, DateTime timestamp)
        {
            var metrics = logs
                .GroupBy(l => new { l.ServiceName, l.Environment })
                .Select(g => new Metric
                {
                    ServiceName = g.Key.ServiceName,
                    MetricName = "LogsPerMinute",
                    Timestamp = timestamp,
                    RequestCount = g.Count(),
                    AverageResponseTime = g.Count() / _aggregationWindow.TotalMinutes,
                    Environment = g.Key.Environment ?? "Unknown",
                    ErrorCount = 0,
                    CpuUsage = 0,
                    MemoryUsage = 0
                })
                .ToList();

            return Task.FromResult(metrics);
        }
    }
}
