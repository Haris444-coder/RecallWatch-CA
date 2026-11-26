using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RecallWatch.Api.Models
{
    // Represents a retailer's response to a product recall.
    public class RetailerNotice
    {
        // Primary key used to uniquely identify each retailer notice.
        [Key]
        public int NoticeId { get; set; }

        // Foreign key connecting the notice to an existing recall.
        public int RecallId { get; set; }

        // Stores the name of the retailer handling the recalled product.
        [Required]
        [MaxLength(200)]
        public string RetailerName { get; set; } = string.Empty;

        // Tracks the retailer's progress in handling the recall.
        // New notices initially have a status of Received.
        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Received";

        // Records when the retailer notice was last updated.
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property used to access the associated recall.
        [ForeignKey(nameof(RecallId))]
        public Recall? Recall { get; set; }
    }
}