namespace Selimetry.DTO
{
    public class MetricsQueryParametersDTO
    {
        public int ? Id { get; set; }
        public string? ServiceName { get; set; }
        public string? MetricName { get; set; }
        public string? Environment { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
    }
}
