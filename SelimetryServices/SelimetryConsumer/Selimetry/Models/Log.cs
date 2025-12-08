using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Selimetry.Models
{
    [Table("Logs")]
    public class Log
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        [JsonPropertyName("serviceName")]
        public string ServiceName { get; set; }

        [Required, MaxLength(20)]
        [JsonPropertyName("level")]
        public string Level { get; set; }  // Info, Warning, Error

        [Required, MaxLength(5000)]
        [JsonPropertyName("message")]
        public string Message { get; set; }

        [Required]
        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; }

        [MaxLength(50)]
        [JsonPropertyName("environment")]
        public string Environment { get; set; }  // e.g., Production, Staging

        [JsonPropertyName("exception")]
        public string? Exception { get; set; }

        // Stored as JSON in DB (optional)
        [JsonPropertyName("metadata")]
        public string? MetadataJson { get; set; }

        [NotMapped]
        public Dictionary<string, string>? Metadata
        {
            get => string.IsNullOrEmpty(MetadataJson)
                ? null
                : System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(MetadataJson);
            set => MetadataJson = System.Text.Json.JsonSerializer.Serialize(value);
        }
    }
}
