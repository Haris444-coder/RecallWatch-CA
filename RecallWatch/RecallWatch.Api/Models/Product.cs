using System.ComponentModel.DataAnnotations;

namespace RecallWatch.Api.Models
{
    // Represents a product that may be affected by a recall.
    public class Product
    {
        // Primary key used to uniquely identify each product.
        [Key]
        public int ProductId { get; set; }

        // Stores the name of the product.
        [Required]
        [MaxLength(300)]
        public string Name { get; set; } = string.Empty;

        // Stores the manufacturer or brand of the product.
        [Required]
        [MaxLength(200)]
        public string Brand { get; set; } = string.Empty;

        // Identifies the product category, such as food or electronics.
        [Required]
        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        // One product can be associated with multiple recall records.
        public ICollection<Recall> Recalls { get; set; }
            = new List<Recall>();
    }
}