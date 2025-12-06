using Selimetry.Models;
namespace Selimetry.Services.MetricsCalculators
{
    public interface IMetricCalculator
    {
        Task<List<Metric>> CalculateMetricsAsync(List<Log> logs, DateTime timestamp);
        string MetricCategory { get; }
    }
}