using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Selimetry.Models
{
    [Table("Logs")]
    public class Log
    {
        [Key]
        public  int  Id { get; set; } 

        [Required, MaxLength(100)]
        public string ServiceName { get; set; }

        [Required, MaxLength(20)]
        public string Level { get; set; }  // Info, Warning, Error

        [Required, MaxLength(5000)]
        public string Message { get; set; }

        [Required]
        public DateTime Timestamp { get; set; }

        [MaxLength(50)]
        public string Environment { get; set; }  // e.g., Production, Staging

        public string? Exception { get; set; }

        // Stored as JSON in DB (optional)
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
