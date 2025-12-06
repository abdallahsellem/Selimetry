using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Selimetry.Models
{
    [Table("Metrics")]
    public class Metric
    {
        [Key]
        public int Id { get; set; } 

        [Required, MaxLength(100)]
        public string ServiceName { get; set; }

        [Required, MaxLength(100)]
        public string MetricName { get; set; }

        [Required]
        public DateTime Timestamp { get; set; }

        [Range(0, 100)]
        public double CpuUsage { get; set; }

        [Range(0, double.MaxValue)]
        public double MemoryUsage { get; set; }

        [Range(0, int.MaxValue)]
        public int RequestCount { get; set; }

        [Range(0, double.MaxValue)]
        public double AverageResponseTime { get; set; }

        [Range(0, int.MaxValue)]
        public int ErrorCount { get; set; }

        [MaxLength(50)]
        public string Environment { get; set; }
    }
}
