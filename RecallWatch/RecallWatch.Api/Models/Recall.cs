using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RecallWatch.Api.Models
{
    // Represents a recall or safety alert affecting a product.
    public class Recall
    {
        // Primary key used to uniquely identify each recall.
        [Key]
        public int RecallId { get; set; }

        // Foreign key connecting the recall to its affected product.
        public int ProductId { get; set; }

        // Stores the title of the recall announcement.
        [Required]
        [MaxLength(500)]
        public string Title { get; set; } = string.Empty;

        // Describes the safety risk associated with the recalled product.
        [Required]
        [MaxLength(2000)]
        public string Hazard { get; set; } = string.Empty;

        // Stores the date on which the recall was announced.
        public DateTime RecallDate { get; set; }

        // Stores the link to the original government recall announcement.
        [Required]
        [MaxLength(1000)]
        [Url]
        public string SourceUrl { get; set; } = string.Empty;

        // Navigation property used to access the associated product.
        [ForeignKey(nameof(ProductId))]
        public Product? Product { get; set; }

        // One recall can have multiple retailer notices.
        public ICollection<RetailerNotice> RetailerNotices { get; set; }
            = new List<RetailerNotice>();
    }
}