using System.ComponentModel.DataAnnotations;

namespace Selimetry.DTO
{
    public class LogsDTO
    {
        [Required]
        public string ServiceName { get; set; }        // e.g., "AuthService"
        public string Level { get; set; }              // e.g., "Info", "Warning", "Error"
        [Required]
        public string Message { get; set; }            // Log message text
        [Required]
        public DateTime Timestamp { get; set; }        // When the log occurred (UTC)
        [Required]
        public string Environment { get; set; }        // e.g., "Production", "Staging"
        public string? Exception { get; set; }         
        public Dictionary<string, string>? Metadata { get; set; } 
    

}
}
