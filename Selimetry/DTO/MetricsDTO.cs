using System.ComponentModel.DataAnnotations;

namespace Selimetry.DTO
{
    public class MetricsDTO
    {
        [Required]
        public string ServiceName { get; set; }       // e.g., "WebApi"
        [Required]
        public DateTime Timestamp { get; set; }       // UTC timestamp
        public double CpuUsage { get; set; }          // in percentage (0–100)
        public double MemoryUsage { get; set; }       // in MB or %
        public int RequestCount { get; set; }         // number of requests processed
        public double AverageResponseTime { get; set; } // in milliseconds
        public int ErrorCount { get; set; }           // errors during interval
        [Required]
        public string Environment { get; set; }       // "Production" / "Staging"
    }
}
